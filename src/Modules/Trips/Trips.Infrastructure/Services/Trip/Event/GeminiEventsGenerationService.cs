using System.ComponentModel;
using System.Globalization;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using Newtonsoft.Json;
using Trips.Domain.Services.Trip.Event;

namespace Trips.Infrastructure.Services.Trip.Event;

public class GeminiEventsGenerationService : IAiEventsGenerationService
{
	private readonly GenerativeModel chatClient;

	public GeminiEventsGenerationService(GenerativeModel chatClient)
	{
		this.chatClient = chatClient;
	}

	public async Task<IEnumerable<AiEventSuggestion>> GenerateEventsAsync(
		EventPromptContext context,
		CancellationToken cancellationToken
	)
	{
		var prompt = PromptSpecification.BuildPrompt(context);

		try
		{
			var response = await chatClient.GenerateContent(
				prompt,
				generationConfig: PromptSpecification.GenerationConfig,
				cancellationToken: cancellationToken
			);

			return ParseResponse(response.Text ?? string.Empty);
		}
		catch (GeminiApiException ex) when (ex.Message.Contains("429") || ex.Message.Contains("RESOURCE_EXHAUSTED"))
		{
			throw new Exception("AI service temporarily unavailable. Please try again in a few seconds.");
		}
	}

	internal static IReadOnlyList<AiEventSuggestion> ParseResponse(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
			throw new JsonException("AI response was empty");

		var response = JsonConvert.DeserializeObject<GeminiEventResponse>(json)
			?? throw new JsonException("Failed to deserialize AI response");

		if (response.Data is null || response.Data.Count == 0)
			throw new JsonException("AI response must contain at least one event suggestion");

		return response.Data.Select(MapSuggestion).ToList();
	}

	private static AiEventSuggestion MapSuggestion(GeminiEventItem item)
	{
		if (string.IsNullOrWhiteSpace(item.Name))
			throw new JsonException("Missing 'name' in AI response");

		if (string.IsNullOrWhiteSpace(item.Description))
			throw new JsonException("Missing 'description' in AI response");

		if (string.IsNullOrWhiteSpace(item.Address))
			throw new JsonException("Missing 'address' in AI response");

		if (item.Metadata is null)
			throw new JsonException("Missing 'metadata' in AI response");

		var startAt = ParseUtcDateTime(item.StartAt, "startAt");
		DateTime? endAt = item.EndAt is null ? null : ParseUtcDateTime(item.EndAt, "endAt");

		return new AiEventSuggestion(
			StartAt: startAt,
			EndAt: endAt,
			Name: item.Name,
			Address: item.Address,
			Description: item.Description,
			Metadata: new Dictionary<string, string>(item.Metadata)
		);
	}

	private static DateTime ParseUtcDateTime(string? value, string fieldName)
	{
		if (string.IsNullOrWhiteSpace(value))
			throw new JsonException($"Missing '{fieldName}' in AI response");

		if (!value.EndsWith('Z'))
			throw new JsonException($"Field '{fieldName}' must be an ISO 8601 UTC timestamp ending with 'Z'");

		if (!DateTimeOffset.TryParse(
			value,
			CultureInfo.InvariantCulture,
			DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
			out var parsed))
		{
			throw new JsonException($"Field '{fieldName}' must be a valid ISO 8601 UTC timestamp");
		}

		return parsed.UtcDateTime;
	}
}

internal sealed class GeminiEventResponse
{
	[JsonProperty("data", Required = Required.Always)]
	[Description("List of event suggestions")]
	public List<GeminiEventItem> Data { get; init; } = [];
}

internal sealed class GeminiEventItem
{
	[JsonProperty("name", Required = Required.Always)]
	[Description("Name of the recommended place.")]
	public string Name { get; init; } = string.Empty;

	[JsonProperty("description", Required = Required.Always)]
	[Description("Short description of the place and why it fits the trip.")]
	public string Description { get; init; } = string.Empty;

	[JsonProperty("address", Required = Required.Always)]
	[Description("Full address of the place.")]
	public string Address { get; init; } = string.Empty;

	[JsonProperty("startAt", Required = Required.Always)]
	[Description("Suggested visit start date in ISO 8601 UTC format ending with Z.")]
	public string StartAt { get; init; } = string.Empty;

	[JsonProperty("endAt", Required = Required.AllowNull)]
	[Description("Suggested visit end date in ISO 8601 UTC format ending with Z or null.")]
	public string? EndAt { get; init; }

	[JsonProperty("metadata", Required = Required.Always)]
	[Description("Dynamic key-value properties. Values must be strings.")]
	public Dictionary<string, string> Metadata { get; init; } = [];
}

internal static class PromptSpecification
{
	public static string BuildPrompt(EventPromptContext context)
	{
		var eventTypesList = string.Join(", ", context.EventTypes);

		var existingEventsBlock = context.ExistingEvents.Count == 0
			? "Nenhum evento ja existe na viagem."
			: string.Join("\n", context.ExistingEvents.Select(e =>
				$"- {e.Name} em {e.StartAt:dd/MM/yyyy HH:mm} ({e.Address ?? "endereco nao informado"})"));

		return $$$"""
		Voce e um agente de recomendacao de lugares para turistas que vao para {{{context.Destination}}}.
		A viagem acontece entre {{{context.TripStartAt:dd/MM/yyyy}}} e {{{context.TripEndAt:dd/MM/yyyy}}} com {{{context.NumberOfParticipants}}} pessoas adultas.

		O usuario solicitou sugestoes de eventos especificamente para o periodo entre {{{context.RangeStartAt:dd/MM/yyyy}}} e {{{context.RangeEndAt:dd/MM/yyyy}}}.
		Recomende ATE {{{context.EventsPerDay}}} lugares por dia dentro desse periodo solicitado.
		Pode recomendar menos do que o maximo se nao houver opcoes suficientes de qualidade dos tipos solicitados.

		Os tipos de eventos desejados pelo usuario sao: {{{eventTypesList}}}.
		Varie entre esses tipos ao longo dos dias quando possivel. Nao sugira eventos de tipos diferentes dos solicitados.

		Deduza o fuso horario local de {{{context.Destination}}} a partir da cidade/estado.
		Pense os horarios de cada evento no horario LOCAL do destino e converta para UTC aplicando o offset desse fuso antes de retornar.

		Eventos que JA EXISTEM na viagem e NAO DEVEM ser sugeridos novamente (nem versoes muito similares dos mesmos lugares):
		{{{existingEventsBlock}}}

		Todos os lugares devem ser obrigatoriamente em {{{context.Destination}}}.
		Retorne somente JSON valido aderente ao schema fornecido.

		Regras obrigatorias:
		- Use o formato final {"data":[{"name":"Nome do lugar","description":"Descricao do lugar","address":"Endereco completo","startAt":"2026-04-02T00:03:00Z","endAt":"2026-04-02T02:03:00Z","metadata":{"avgCost":"low","activityType":"gastronomic"}}]}.
		- startAt deve ser sempre um timestamp ISO 8601 em UTC terminando com Z, ja convertido do horario local do destino.
		- endAt deve ser um timestamp ISO 8601 em UTC terminando com Z ou null, ja convertido do horario local do destino.
		- startAt e endAt devem estar dentro do periodo solicitado pelo usuario.
		- metadata deve ser sempre um objeto chave-valor com valores string.
		- metadata.activityType deve OBRIGATORIAMENTE conter exatamente um dos tipos solicitados ({{{eventTypesList}}}) indicando a categoria do evento sugerido.
		- Quando informar custo medio, use metadata.avgCost com apenas um destes valores: low, medium ou high.
		- Nao inclua markdown, comentarios, explicacoes ou texto fora do JSON.
		- Considere eventos a partir das 09:00 no horario LOCAL do destino (converta para UTC ao preencher startAt).
		""";
	}

	public static readonly GenerationConfig GenerationConfig = new()
	{
		ResponseMimeType = "application/json",
		ResponseJsonSchema = OutputSchema,
		CandidateCount = 1,
		Temperature = 1,
		MaxOutputTokens = 16384,
		ThinkingConfig = new ThinkingConfig
		{
			ThinkingBudget = 0
		}
	};

	public static readonly object OutputSchema = new Dictionary<string, object>
	{
		["type"] = "object",
		["required"] = new[] { "data" },
		["propertyOrdering"] = new[] { "data" },
		["properties"] = new Dictionary<string, object>
		{
			["data"] = new Dictionary<string, object>
			{
				["type"] = "array",
				["items"] = new Dictionary<string, object>
				{
					["type"] = "object",
					["required"] = new[] { "name", "description", "address", "startAt", "endAt", "metadata" },
					["propertyOrdering"] = new[] { "name", "description", "address", "startAt", "endAt", "metadata" },
					["properties"] = new Dictionary<string, object>
					{
						["name"] = new Dictionary<string, object>
						{
							["type"] = "string",
							["description"] = "Name of the recommended place."
						},
						["description"] = new Dictionary<string, object>
						{
							["type"] = "string",
							["description"] = "Short description of the place and why it fits the trip."
						},
						["address"] = new Dictionary<string, object>
						{
							["type"] = "string",
							["description"] = "Full address of the place."
						},
						["startAt"] = new Dictionary<string, object>
						{
							["type"] = "string",
							["format"] = "date-time",
							["description"] = "Suggested visit start date and time in ISO 8601 UTC format, always ending with Z."
						},
						["endAt"] = new Dictionary<string, object>
						{
							["anyOf"] = new object[]
							{
								new Dictionary<string, object>
								{
									["type"] = "string",
									["format"] = "date-time"
								},
								new Dictionary<string, object>
								{
									["type"] = "null"
								}
							},
							["description"] = "Suggested visit end date and time in ISO 8601 UTC format ending with Z, or null when unknown."
						},
						["metadata"] = new Dictionary<string, object>
						{
							["type"] = "object",
							["description"] = "Dynamic key-value properties for the event. Every value must be a string.",
							["required"] = new[] { "activityType" },
							["propertyOrdering"] = new[] { "activityType", "avgCost" },
							["properties"] = new Dictionary<string, object>
							{
								["activityType"] = new Dictionary<string, object>
								{
									["type"] = "string",
									["description"] = "The event category. Must be exactly one of the requested event types."
								},
								["avgCost"] = new Dictionary<string, object>
								{
									["type"] = "string",
									["description"] = "Average cost: one of low, medium or high."
								}
							},
							["additionalProperties"] = new Dictionary<string, object>
							{
								["type"] = "string"
							}
						}
					}
				}
			}
		}
	};
}
