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

			Console.WriteLine("++++++++++++Retorno da IA: "+response.Text);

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
	public static string BuildPrompt(EventPromptContext context) => $$$"""
	Voce e um agente de recomendacao de lugares para turistas que vao para {{{context.Destination}}}.
	Os participantes dessa viagem preferem aventura e vida noturna.
	A viagem acontece entre {{{context.StartAt:dd/MM/yyyy}}} e {{{context.EndAt:dd/MM/yyyy}}} com {{{context.NumberOfParticipants}}} pessoas adultas.

	Recomende exatamente 2 lugares para cada dia da viagem.
	Todos os lugares devem ser obrigatoriamente em {{{context.Destination}}}.
	Retorne somente JSON valido aderente ao schema fornecido.

	Regras obrigatorias:
	- Use o formato final {"data":[{"name":"Nome do lugar","description":"Descricao do lugar","address":"Endereco completo","startAt":"2026-04-02T00:03:00Z","endAt":"2026-04-02T02:03:00Z","metadata":{"avgCost":"low"}}]}.
	- startAt deve ser sempre um timestamp ISO 8601 em UTC terminando com Z.
	- endAt deve ser um timestamp ISO 8601 em UTC terminando com Z ou null.
	- metadata deve ser sempre um objeto chave-valor com valores string.
	- Quando informar custo medio, use metadata.avgCost com apenas um destes valores: low, medium ou high.
	- Nao inclua markdown, comentarios, explicacoes ou texto fora do JSON.
	""";

	public static readonly GenerationConfig GenerationConfig = new()
	{
		ResponseMimeType = "application/json",
		ResponseJsonSchema = OutputSchema,
		CandidateCount = 1,
		Temperature = 1,
		MaxOutputTokens = 10000,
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
