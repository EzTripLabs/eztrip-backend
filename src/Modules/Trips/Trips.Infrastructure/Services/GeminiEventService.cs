using System.Text.Json;
using System.Text.Json.Nodes;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using Trips.Domain.Services.Trip.Event;

namespace Trips.Infrastructure.Services;

public class GeminiEventService : IAiEventService
{
	private readonly GenerativeModel chatClient;

	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
	};

	public GeminiEventService(GenerativeModel chatClient)
	{
		this.chatClient = chatClient;
	}

	public async Task<IEnumerable<AiEventSuggestion>> GenerateEventsAsync(
		EventPromptContext context,
		CancellationToken cancellationToken)
	{
		var prompt = $$"""
			Você é um Agente de recomendação de lugares para turistas que vão para *{{context.Destination}}*,
			os participantes dessa viagem tem as seguintes preferências: *aventura e vida noturna*.
			A viagem vai ocorrer entre os dias *{{context.StartAt:dd/MM/yyyy}} a {{context.EndAt:dd/MM/yyyy}}* com no total *{{context.NumberOfParticipants}} pessoas adultas*.
			Sua função é recomendar 2 lugares para cada dia de viagem considerando o que foi dito anteriormente.
			Sempre que retornar você deve seguir estritamente as regras abaixo:
			- Retorne as recomendações em formato JSON da seguinte forma:
			{"data": [{"date": "01/01/2026", "places": [{"name": "Nome do lugar", "expected_time": "14:00", "address": "Endereço completo", "description": "Descrição do lugar", "avg_cost": "low"}]}]}.
			- O campo "avg_cost" deve ser um dos valores: "low", "medium" ou "high".
			- O campo "expected_time" deve ser o horário sugerido para visita no formato HH:mm.
			- Todos os lugares citados devem ser sem exceção no local da viagem citado.
			- RETORNE SOMENTE O JSON SEM NENHUM OUTRO TEXTO FORA DO ESCOPO.
			""";

		try
		{
			var response = await chatClient.GenerateContent(
				prompt,
				cancellationToken: cancellationToken
			);

			var text = response.Text ?? string.Empty;

			if (text.StartsWith("```"))
			{
				var firstNewline = text.IndexOf('\n');
				var lastFence = text.LastIndexOf("```");
				if (firstNewline > 0 && lastFence > firstNewline)
					text = text[(firstNewline + 1)..lastFence].Trim();
			}

			return ParseResponse(text);
		}
		catch (GeminiApiException ex) when (ex.Message.Contains("429") || ex.Message.Contains("RESOURCE_EXHAUSTED"))
		{
			throw new Exception("AI service temporarily unavailable. Please try again in a few seconds.");
		}
	}

	private static readonly HashSet<string> CoreFields = ["name", "expected_time", "address", "description"];

	private static List<AiEventSuggestion> ParseResponse(string json)
	{
		var response = JsonSerializer.Deserialize<GeminiEventResponse>(json, JsonOptions)
			?? throw new JsonException("Failed to deserialize AI response");

		var suggestions = new List<AiEventSuggestion>();

		foreach (var dayEntry in response.Data)
		{
			var date = DateTime.Parse(dayEntry.Date);

			foreach (var placeNode in dayEntry.Places)
			{
				var name = placeNode["name"]?.GetValue<string>()
					?? throw new JsonException("Missing 'name' in AI response");
				var expectedTime = placeNode["expected_time"]?.GetValue<string>()
					?? throw new JsonException("Missing 'expected_time' in AI response");
				var address = placeNode["address"]?.GetValue<string>();
				var description = placeNode["description"]?.GetValue<string>();

				var dateTime = date.Date.Add(TimeSpan.ParseExact(expectedTime, "hh\\:mm", null));

				var extras = new JsonObject();
				foreach (var prop in placeNode.AsObject())
				{
					if (!CoreFields.Contains(prop.Key))
						extras[prop.Key] = prop.Value?.DeepClone();
				}

				var locationDetails = extras.Count > 0 ? extras.ToJsonString() : null;

				suggestions.Add(new AiEventSuggestion(dateTime, name, address, description, locationDetails));
			}
		}

		return suggestions;
	}
}

internal record GeminiEventResponse(List<GeminiDayEntry> Data);

internal record GeminiDayEntry(string Date, List<JsonNode> Places);
