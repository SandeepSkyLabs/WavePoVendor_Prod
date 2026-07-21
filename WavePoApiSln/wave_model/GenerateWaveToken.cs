using System.Net.Http.Headers;
using System.Text;

namespace WavePoApiSln.wave_model
{
    public class GenerateWaveToken
    {
        public async Task<string> GenerateToken()
        {
            string username = "sb-9a404e06-fe55-480a-90e8-3b9ad65d3cbb!b1122|it-rt-wave-prd-t0ayj2q2!b68";
            string password = "87bbc775-3494-4ba3-9c5a-ff56036a6e12$ikmnH0fCap9f5EQf_3QdfoXjPPVQ4qA1P0QON2Q0KJU=";

            // Convert username:password to Base64
            var authToken = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{username}:{password}")
            );

            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://wave-prd-t0ayj2q2.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials"
                );

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Basic", authToken);

                var response = await client.SendAsync(request);

                string result = await response.Content.ReadAsStringAsync();
                //var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

                return result;
            }
        }
    }
}
