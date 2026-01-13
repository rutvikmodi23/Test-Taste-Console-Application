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

        public async Task<IEnumerable<Planet>> GetAllPlanetsAsync()
        {
            try
            {
                var planetsResult = new List<Planet>();

                //_httpClientService.Client.DefaultRequestHeaders.Authorization =
                //    new AuthenticationHeaderValue("Bearer", UriPath.GetApiKey);

                var response = await _httpClientService.Client
                    .GetAsync(UriPath.GetAllPlanetsWithMoonsQueryParameters);

                if (!response.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn(
                        $"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                    return planetsResult;
                }

                var content = await response.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);

                if (results?.Bodies == null)
                    return planetsResult;

                Console.WriteLine("Processing planets and moons...");
                ConsoleWriter.CreateEmptyLines(1);

                foreach (var planetDto in results.Bodies)
                {
                    if (planetDto.Moons != null && planetDto.Moons.Any())
                    {
                        var moonTasks = planetDto.Moons.Select(async moon =>
                        {
                            var moonResponse = await _httpClientService.Client
                                .GetAsync(UriPath.GetMoonByIdQueryParameters + moon.URLId);

                            var moonContent = await moonResponse.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<MoonDto>(moonContent);
                        });

                        var moonDtos = await Task.WhenAll(moonTasks);
                        planetDto.Moons = new Collection<MoonDto>(moonDtos);
                    }

                    planetsResult.Add(new Planet(planetDto));
                }

                return planetsResult;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error(ex.ToString());
                return Enumerable.Empty<Planet>();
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
