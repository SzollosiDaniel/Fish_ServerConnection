using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Fish_Server
{
    public class ServerConnection
    {
        HttpClient client = new();
        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }
        public async Task<List<Fish>> GetFishes()
        {
            try
            {
                HttpResponseMessage respone = await client.GetAsync("/fish");
                respone.EnsureSuccessStatusCode();
                List<Fish> result = JsonSerializer.Deserialize<List<Fish>>(await respone.Content.ReadAsStringAsync());
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }
        public async Task<bool> PostFish(string type, double weight)
        {
            try
            {
                var asd = new { type, weight };
                string json = JsonSerializer.Serialize(asd);
                StringContent sendThis = new StringContent(json, Encoding.UTF8, "Application/JSON");
                HttpResponseMessage response = await client.PostAsync("/fish", sendThis);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        } 
    }
}
