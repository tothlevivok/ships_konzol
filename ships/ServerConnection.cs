using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ships
{
    public class ServerConnection
    {
        HttpClient client;
        public ServerConnection(string url)
        {
            client = new HttpClient();
            client.BaseAddress = new Uri(url);
        }

        public async Task<bool> Login(string username, string password)
        {
            try
            {
                User user = new(username, password);
                string jsonString = JsonSerializer.Serialize(user);
                StringContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync("/login", content);
                response.EnsureSuccessStatusCode();
                Token result = JsonSerializer.Deserialize<Token>(await response.Content.ReadAsStringAsync());
                client.DefaultRequestHeaders.Add("authorization", result.token);
                Console.WriteLine(result.message);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public async Task<List<Ship>> GetShips()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/ships");
                response.EnsureSuccessStatusCode();
                List<Ship> ships = JsonSerializer.Deserialize<List<Ship>>(await response.Content.ReadAsStringAsync());
                return ships;

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }

        public async Task<List<Ship>> GetMyShips()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/myships");
                response.EnsureSuccessStatusCode();
                List<Ship> ships = JsonSerializer.Deserialize<List<Ship>>(await response.Content.ReadAsStringAsync());
                return ships;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }

        public async Task PostShip(string name, double length)
        {
            try
            {
                Ship newShip = new(name, length);
                string jsonString = JsonSerializer.Serialize(newShip);
                StringContent content = new(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync("/myships", content);
                response.EnsureSuccessStatusCode();
                ServerResponse result = JsonSerializer.Deserialize<ServerResponse>(await response.Content.ReadAsStringAsync());
                Console.WriteLine(result.message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void Logout()
        {
            client.DefaultRequestHeaders.Clear();
        }
    }
}
