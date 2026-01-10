using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class PlanetService : IPlanetService
    {
        private readonly HttpClientService _httpClientService;

        public PlanetService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            try
            {
                var allPlanetsWithTheirMoons = new Collection<Planet>();

                _httpClientService.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "209fcdb3-25b6-4bed-9759-24dd6f225e7b");

                var response = _httpClientService.Client
                    .GetAsync(UriPath.GetAllPlanetsWithMoonsQueryParameters)
                    .Result;

                //If the status code isn't 200-299, then the function returns an empty collection.
                if (!response.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                    return allPlanetsWithTheirMoons;
                }

                var content = response.Content.ReadAsStringAsync().Result;

                //The JSON converter uses DTO's, that can be found in the DataTransferObjects folder, to deserialize the response content.
                var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);

                //The JSON converter can return a null object. 
                if (results == null) return allPlanetsWithTheirMoons;

                Console.WriteLine("Processing planets and moons...");

                //If the planet doesn't have any moons, then it isn't added to the collection.
                foreach (var planet in results.Bodies)
                {
                    if (planet.Moons != null)
                    {
                        var newMoonsCollection = new Collection<MoonDto>();
                        foreach (var moon in planet.Moons)
                        {
                            var moonResponse = _httpClientService.Client
                                .GetAsync(UriPath.GetMoonByIdQueryParameters + moon.URLId)
                                .Result;
                            var moonContent = moonResponse.Content.ReadAsStringAsync().Result;
                            newMoonsCollection.Add(JsonConvert.DeserializeObject<MoonDto>(moonContent));
                        }
                        planet.Moons = newMoonsCollection;

                    }
                    allPlanetsWithTheirMoons.Add(new Planet(planet));
                }

                return allPlanetsWithTheirMoons.ToArray();

            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"{ex.Message}");
                return new Collection<Planet>();
            }
        }
        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            for (int i = 0; i < normalizedString.Length; i++)
            {
                char c = normalizedString[i];
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC);
        }
    }
}
