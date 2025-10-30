using AirlinesMVC.Models;
using AirlinesMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace AirlinesMVC.Controllers
{
    public class AircraftController : Controller
    {
        protected IAuthService _authService;
        public AircraftController(IAuthService authService) 
        { 
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var aircraftWorkList = await GetAircraftWorkAsync();
                return View(aircraftWorkList);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading aircraft work data: {ex.Message}";
                return View(new List<AircraftWork>());
            }
        }

        private async Task<List<AircraftWork>> GetAircraftWorkAsync()
        {
            var token = await _authService.GetTokenAsync();
            var request = new HttpRequestMessage(HttpMethod.Get, "https://adt-1-demo.corporate.ifs.com/main/ifsapplications/projection/v1/Aircraft_Work.svc/Aircraft_Work");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Add("client_id", "UA_TEST");
            request.Headers.Add("client_secret", "kvxt0zpxDYqi3cBKGR67TGT3PvAYzPKb");
            request.Headers.Add("Cookie", "ifs-sticky=1761677012.851.44.493149|450e6a96c03e6265271c46f59af79e25");
            
            HttpResponseMessage? response;
            using (var client = new HttpClient())
            {
                response = await client.SendAsync(request);
            }
            response.EnsureSuccessStatusCode();
            
            var jsonResponse = await response.Content.ReadAsStringAsync();
            
            // Handle both single object and array responses
            if (jsonResponse.TrimStart().StartsWith("["))
            {
                return JsonConvert.DeserializeObject<List<AircraftWork>>(jsonResponse) ?? new List<AircraftWork>();
            }
            else
            {
                var singleItem = JsonConvert.DeserializeObject<AircraftWork>(jsonResponse);
                return singleItem != null ? new List<AircraftWork> { singleItem } : new List<AircraftWork>();
            }
        }
    }
}
