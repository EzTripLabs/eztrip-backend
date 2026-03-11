using System.Text.Json;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using Trips.Domain.Services.Trip.RoadMap;

namespace Trips.Infrastructure.Services;

public class GeminiRoadMapService : IAiRoadMapService
{
	private readonly GenerativeModel chatClient;

	public GeminiRoadMapService(GenerativeModel chatClient)
	{
		this.chatClient = chatClient;
	}

	public async Task<IEnumerable<AiRoadMapSuggestion>> GenerateRoadMapAsync(
		RoadMapPromptContext context,
		CancellationToken cancellationToken)
	{
		int days = (context.EndAt - context.StartAt).Days + 1;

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
			throw new Exception("Serviço de IA temporariamente indisponível. Tente novamente em alguns segundos.");
		}
	}

	private static List<AiRoadMapSuggestion> ParseResponse(string json)
	{
		var suggestions = new List<AiRoadMapSuggestion>();

		using var document = JsonDocument.Parse(json);
		var data = document.RootElement.GetProperty("data");

		foreach (var dayEntry in data.EnumerateArray())
		{
			var dateStr = dayEntry.GetProperty("date").GetString();
			DateTime date = DateTime.Parse(dateStr!);

			var places = dayEntry.GetProperty("places");

			foreach (var place in places.EnumerateArray())
			{
				var name = place.GetProperty("name").GetString()!;
				var expectedTimeStr = place.GetProperty("expected_time").GetString()!;
				var expectedTime = TimeOnly.ParseExact(expectedTimeStr, "HH:mm");
				var address = place.TryGetProperty("address", out var addr) ? addr.GetString() : null;
				var description = place.TryGetProperty("description", out var desc) ? desc.GetString() : null;
				var avgCost = place.TryGetProperty("avg_cost", out var cost) ? cost.GetString() : null;

				suggestions.Add(new AiRoadMapSuggestion(date, name, expectedTime, address, description, avgCost));
			}
		}

		return suggestions;
	}
}
