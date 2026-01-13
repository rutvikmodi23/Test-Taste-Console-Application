using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Headers;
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
    public class MoonService : IMoonService
    {
        private readonly HttpClientService _httpClientService;


        public MoonService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<IEnumerable<Moon>> GetAllMoonsAsync()
        {
            try
            {
                //_httpClientService.Client.DefaultRequestHeaders.Authorization =
                //    new AuthenticationHeaderValue("Bearer", UriPath.GetApiKey);

                var response = await _httpClientService.Client
                    .GetAsync(UriPath.GetAllMoonsWithMassQueryParameters);

                if (!response.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn(
                        $"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                    return Enumerable.Empty<Moon>();
                }

                var content = await response.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);

                if (results?.Bodies == null)
                    return Enumerable.Empty<Moon>();

                Console.WriteLine("Processing moons...");
                ConsoleWriter.CreateEmptyLines(1);

                return results.Bodies.Select(dto => new Moon(dto)).ToList();
            }
            catch (Exception ex)
            {
                Logger.Instance.Error(ex.ToString());
                return Enumerable.Empty<Moon>();
            }
        }
    }
}
