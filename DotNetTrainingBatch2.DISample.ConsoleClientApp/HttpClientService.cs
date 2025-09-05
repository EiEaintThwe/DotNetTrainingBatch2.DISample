using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DotNetTrainingBatch2.DISample.ConsoleClientApp
{
    public class HttpClientService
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
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("https://localhost:7081/api/productv2/list/1/10");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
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

            var jsonStr = JsonConvert.SerializeObject(item);
            Console.WriteLine(jsonStr);

            StringContent content = new StringContent(jsonStr, Encoding.UTF8, Application.Json);

            HttpClient client = new HttpClient();
            var response = await client.PostAsync("https://localhost:7081/api/productv2", content);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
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

            var jsonStr = JsonConvert.SerializeObject(item);
            Console.WriteLine(jsonStr);

            StringContent content = new StringContent(jsonStr, Encoding.UTF8, Application.Json);

            HttpClient client = new HttpClient();
            var response = await client.PatchAsync($"https://localhost:7081/api/productv2/{item.ProductId}", content);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                Console.WriteLine(json);
            }

        }
        private async Task DeleteAsync()
        {
            HttpClient client = new HttpClient();
            var response = await client.DeleteAsync("https://localhost:7081/api/productv2/12");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                Console.WriteLine(json);
            }
        }
    }

    public  class ProductModel
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = null!;

        public string ProductName { get; set; } = null!;

        public decimal Price { get; set; }

        public bool DeleteFlag { get; set; }
    }
}
