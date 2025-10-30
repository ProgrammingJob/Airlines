using Newtonsoft.Json.Linq;
namespace AirlinesMVC.Services
{
    public class AuthService :IAuthService
    {
        public async Task<string?> GetTokenAsync()
        {
            var tokenEndpoint = "https://adt-1-demo.corporate.ifs.com/auth/realms/presales1/protocol/openid-connect/token";
            var content = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_id", "UA_TEST"),
                new KeyValuePair<string, string>("client_secret", "kvxt0zpxDYqi3cBKGR67TGT3PvAYzPKb"),
                new KeyValuePair<string, string>("scope", "openid microprofile-jwt")
            ]);
            HttpResponseMessage? response;
            using (var client = new HttpClient())
            {
                response = await client.PostAsync(tokenEndpoint, content);
                response.EnsureSuccessStatusCode();
            }  
            var responseString = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(responseString);
            string? token = Convert.ToString(json["access_token"]);
            return token;
        }
    }
}
