using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.CreateRoadMap;

public class GeminiRoadMapService : IAiRoadMapService
{
	private readonly GenerativeModel chatClient;

	public GeminiRoadMapService(GenerativeModel chatClient)
	{
		this.chatClient = chatClient;
	}

	public async Task<string> GenerateRoadMapAsync(
		RoadMapPromptContext context,
		CancellationToken cancellationToken)
	{

		int days = (context.EndAt - context.StartAt).Days + 1;

		var prompt = $$"""
			Você é um Agente de recomendação de lugares para turistas que vão para *{{context.Destination}}*,
			os participantes dessa viagem tem as seguintes preferências: *aventura e vida noturna*. 
			A viagem vai ocorrer entre os dias *{{context.StartAt:dd/MM/yyyy}} a {{context.EndAt:dd/MM/yyyy}}* com no total *{{context.NumberOfParticipants}} pessoas adultas*. 
			Sua função é recomendar 2 lugar para cada dia de viagem considerando o que foi dito anteriormente.
			Sempre que retornar você deve seguir estritamente as regras abaixo:
			- Retorne as recomendações em formato JSON da seguinte forma: 
			{data: [{date: "01/01/2026", places: [{title: "Title 1", description: "Description1", avg_cost: "low|medium|high"}]}]}.
			- Todos os lugares citados devem ser sem exceção no local da viagem citado.
			- RETORNE SOMENTE O JSON SEM NENHUMA OUTRO TEXTO FORA DO ESCOPO.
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

			return text;
		}
		catch (GeminiApiException ex) when (ex.Message.Contains("429") || ex.Message.Contains("RESOURCE_EXHAUSTED"))
		{
			throw new Exception("Serviço de IA temporariamente indisponível. Tente novamente em alguns segundos.");
		}
	}
}
