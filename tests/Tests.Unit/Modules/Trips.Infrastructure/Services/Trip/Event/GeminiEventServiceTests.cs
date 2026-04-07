using Trips.Infrastructure.Services.Trip.Event;

namespace Tests.Unit.Modules.Trips.Infrastructure.Services.Trip.Event;

public class GeminiEventServiceTests
{
	[Fact]
	public void ParseResponse_Should_Map_Typed_Response_With_EndAt_And_Metadata()
	{
		var json = """
			{
			  "data": [
			    {
			      "name": "Beco do Batman",
			      "description": "Arte urbana e bares por perto.",
			      "address": "Rua Goncalo Afonso, Sao Paulo - SP",
			      "startAt": "2026-04-02T18:00:00Z",
			      "endAt": "2026-04-02T20:30:00Z",
			      "metadata": {
			        "avgCost": "medium",
			        "category": "nightlife"
			      }
			    }
			  ]
			}
			""";

		var suggestions = GeminiEventsGenerationService.ParseResponse(json);
		var suggestion = Assert.Single(suggestions);

		Assert.Equal("Beco do Batman", suggestion.Name);
		Assert.Equal(DateTimeKind.Utc, suggestion.StartAt.Kind);
		Assert.Equal(new DateTime(2026, 4, 2, 18, 0, 0, DateTimeKind.Utc), suggestion.StartAt);
		Assert.Equal(new DateTime(2026, 4, 2, 20, 30, 0, DateTimeKind.Utc), suggestion.EndAt);
		Assert.Equal("medium", suggestion.Metadata["avgCost"]);
		Assert.Equal("nightlife", suggestion.Metadata["category"]);
	}

	[Fact]
	public void ParseResponse_Should_Accept_Null_EndAt()
	{
		var json = """
			{
			  "data": [
			    {
			      "name": "MASP",
			      "description": "Museu com acervo classico.",
			      "address": "Avenida Paulista, 1578, Sao Paulo - SP",
			      "startAt": "2026-04-02T10:00:00Z",
			      "endAt": null,
			      "metadata": {
			        "avgCost": "low"
			      }
			    }
			  ]
			}
			""";

		var suggestions = GeminiEventsGenerationService.ParseResponse(json);
		var suggestion = Assert.Single(suggestions);

		Assert.Null(suggestion.EndAt);
		Assert.Equal("low", suggestion.Metadata["avgCost"]);
	}

	[Fact]
	public void ParseResponse_Should_Fail_When_Data_Is_Empty()
	{
		var json = """{"data": []}""";

		var ex = Assert.Throws<Newtonsoft.Json.JsonException>(() => GeminiEventsGenerationService.ParseResponse(json));

		Assert.Contains("at least one event suggestion", ex.Message);
	}

	[Fact]
	public void ParseResponse_Should_Fail_When_StartAt_Is_Not_Utc_Iso()
	{
		var json = """
			{
			  "data": [
			    {
			      "name": "Parque Ibirapuera",
			      "description": "Area verde e lazer.",
			      "address": "Av. Pedro Alvares Cabral, Sao Paulo - SP",
			      "startAt": "2026-04-02 10:00:00",
			      "endAt": null,
			      "metadata": {
			        "avgCost": "low"
			      }
			    }
			  ]
			}
			""";

		var ex = Assert.Throws<Newtonsoft.Json.JsonException>(() => GeminiEventsGenerationService.ParseResponse(json));

		Assert.Contains("startAt", ex.Message);
		Assert.Contains("UTC", ex.Message);
	}
}
