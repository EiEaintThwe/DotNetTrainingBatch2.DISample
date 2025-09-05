using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DotNetTrainingBatch2.DISample.ConsoleClientApp
{
    public class RestClientService
    {
        public async Task RunAsync()
        {
            //await ReadAsync();
            await CreateAsync();
            await UpdateAsync();
            await DeleteAsync();
        }

        private async Task ReadAsync()
        {
            RestClient client = new RestClient();
            RestRequest request = new RestRequest("https://localhost:7081/api/productv2/list/1/10", Method.Get);
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json =response.Content!;
                Console.WriteLine(json);
            }
        }

        private async Task CreateAsync()
        {
            var item = new ProductModel()
            {
                DeleteFlag = false,
                Price = 100,
                ProductCode = "Test001",
                ProductName = "Test"
            };

            //var jsonStr = JsonConvert.SerializeObject(item);
            //Console.WriteLine(jsonStr);

            //StringContent content = new StringContent(jsonStr, Encoding.UTF8, Application.Json);

            //RestClient client = new RestClient();
            //var response = await client.PostAsync("https://localhost:7081/api/productv2", content);

            RestClient client = new RestClient();
            RestRequest request = new RestRequest("https://localhost:7081/api/productv2", Method.Post);
            request.AddJsonBody(item);
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json =response.Content!;
                Console.WriteLine(json);
            }

        }

        private async Task UpdateAsync()
        {
            var item = new ProductModel()
            {
                DeleteFlag = false,
                Price = 100,
                ProductCode = "Test001",
                ProductName = "Test",
                ProductId = 11
            };

            //var jsonStr = JsonConvert.SerializeObject(item);
            //Console.WriteLine(jsonStr);

            //StringContent content = new StringContent(jsonStr, Encoding.UTF8, Application.Json);

            //RestClient client = new RestClient();
            //var response = await client.PatchAsync($"https://localhost:7081/api/productv2/{item.ProductId}", content);

            RestClient client = new RestClient();
            RestRequest request = new RestRequest($"https://localhost:7081/api/productv2/{item.ProductId}", Method.Patch);
            request.AddJsonBody(item);
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json = response.Content!;
                Console.WriteLine(json);
            }
           
        }
        private async Task DeleteAsync()
        {
            //RestClient client = new RestClient();
            //var response = await client.DeleteAsync("https://localhost:7081/api/productv2/12");
            RestClient client = new RestClient();
            RestRequest request = new RestRequest("https://localhost:7081/api/productv2/12", Method.Delete);
           
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessStatusCode)
            {
                string json = response.Content!;
                Console.WriteLine(json);
            }
        }
    }
}
