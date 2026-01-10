using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        public IEnumerable<Moon> GetAllMoons()
        {
            try
            {
                _httpClientService.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "209fcdb3-25b6-4bed-9759-24dd6f225e7b");

                var response = _httpClientService.Client
                    .GetAsync(UriPath.GetAllMoonsWithMassQueryParameters)
                    .Result;

                //If the status code isn't 200-299, then the function returns an empty collection.
                if (!response.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                    return new Collection<Moon>();
                }

                var content = response.Content.ReadAsStringAsync().Result;

                //The JSON converter uses DTO's, that can be found in the DataTransferObjects folder, to deserialize the response content.
                var allMoons = new Collection<Moon>();
                var results = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);

                //The JSON converter can return a null object. 
                if (results == null) return new Collection<Moon>();

                Console.WriteLine("Processing moons...");
                foreach (MoonDto moonDto in results.Bodies)
                {
                    allMoons.Add(new Moon(moonDto));
                }

                return allMoons;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"{ex.Message}");
                return new Collection<Moon>();
            }
        }
    }
}
