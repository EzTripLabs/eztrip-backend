using System.Text.Json;
using System.Text.Json.Serialization;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using Trips.Domain.Services.Trip.RoadMap;

namespace Trips.Infrastructure.Services;

public class GeminiRoadMapService : IAiRoadMapService
{
	private readonly GenerativeModel chatClient;

	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
	};

	public GeminiRoadMapService(GenerativeModel chatClient)
	{
		this.chatClient = chatClient;
	}

	public async Task<IEnumerable<AiRoadMapSuggestion>> GenerateRoadMapAsync(
		RoadMapPromptContext context,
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
			var response = await chatClient.GenerateContent(prompt);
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

	private static List<AiRoadMapSuggestion> ParseResponse(string json)
	{
		var response = JsonSerializer.Deserialize<GeminiRoadMapResponse>(json, JsonOptions)
			?? throw new JsonException("Failed to deserialize AI response");

		var suggestions = new List<AiRoadMapSuggestion>();

		foreach (var dayEntry in response.Data)
		{
			var date = DateTime.Parse(dayEntry.Date);

			foreach (var place in dayEntry.Places)
			{
				var dateTime = date.Date.Add(TimeSpan.ParseExact(place.ExpectedTime, "hh\\:mm", null));
				suggestions.Add(new AiRoadMapSuggestion(dateTime, place.Name, place.Address, place.Description, place.AvgCost));
			}
		}

		return suggestions;
	}
}

internal record GeminiRoadMapResponse(List<GeminiDayEntry> Data);

internal record GeminiDayEntry(string Date, List<GeminiPlaceEntry> Places);

internal record GeminiPlaceEntry(
	string Name,
	string ExpectedTime,
	string? Address,
	string? Description,
	string? AvgCost);
