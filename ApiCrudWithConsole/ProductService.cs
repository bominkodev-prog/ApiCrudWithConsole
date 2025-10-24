using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ApiCrudWithConsole
{
    public class ProductService
    {
        string ApiUrl = "https://localhost:7269";
        string Endpoint = "/api/productv2";
        private readonly HttpClient _client;



        public ProductService()
        {
            _client = new HttpClient()
            {
                BaseAddress = new Uri(ApiUrl)
            };
            
        }


        public async Task<ProductListResponceDto> GetData()
        {
            
            var responce = await _client.GetAsync(Endpoint);

            if (responce.IsSuccessStatusCode)
            {
                string json = await responce.Content.ReadAsStringAsync();

                var lst = JsonConvert.DeserializeObject<ProductListResponceDto>(json);

                return lst!;
            }

            return new ProductListResponceDto();
        }
       public async Task<ProductListResponceDto> GetDatabyId(string id)
        {
            var responce = await _client.GetAsync($"{Endpoint}/{id}");

            string json = await responce.Content.ReadAsStringAsync();
            var lst = JsonConvert.DeserializeObject<ProductListResponceDto>(json);

            return lst!;
        }

        public async Task<CreateResponceDto> CreateProduct(ProductCreaterequestDto request)
        {
            var jsonStr = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(jsonStr, Encoding.UTF8, Application.Json);
            var responce = await _client.PostAsync(Endpoint, content);
            string json = await responce.Content.ReadAsStringAsync();
            var model = JsonConvert.DeserializeObject<CreateResponceDto>(json);
            return model ?? new CreateResponceDto();

        }

        public async Task<UpdateResponceDto> UpdateProduct(ProductUpdaterequestDto request)
        {
            var jsonStr = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(jsonStr, Encoding.UTF8, Application.Json);
            var responce = await _client.PatchAsync($"{Endpoint}/{request.ProductId}", content);
            string json = await responce.Content.ReadAsStringAsync();
            var model = JsonConvert.DeserializeObject<UpdateResponceDto>(json);
            return model ?? new UpdateResponceDto();

        }

        public async Task<DeleteResponceDto> DeleteProduct(ProductDeleterequestDto request)
        {
            var responce = await _client.DeleteAsync($"{Endpoint}/{request.ProductId}");
            string json = await responce.Content.ReadAsStringAsync();
            var model = JsonConvert.DeserializeObject<DeleteResponceDto>(json);
            return model ?? new DeleteResponceDto();

        }


        public class ProductDto
        {
            public string ProductId { get; set; }
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public bool DeleteFlage { get; set; }
        }

        public class ProductCreaterequestDto
        {
           
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }

        }

        public class CreateResponceDto
        {
            public string Message { get; set; }
            public bool Issuccess { get; set; }
        }

        public class ProductUpdaterequestDto
        {
            public string ProductId { get; set; }
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }

        }

        public class UpdateResponceDto
        {
            public string Message { get; set; }
            public bool Issuccess { get; set; }
        }

        public class ProductDeleterequestDto
        {
            public string ProductId { get; set; }
        }

        public class DeleteResponceDto
        {
            public string Message { get; set; }
            public bool Issuccess { get; set; }
        }

        public class ProductListResponceDto
        {
            public List<ProductDto> Data { get; set; }
            public string Message { get; set; }
            public bool Issuccess { get; set; }
        }

        //public class ProductListResponceDtobyId
        //{
        //    public List<ProductDto> Data { get; set; }
        //    public string Message { get; set; }
        //    public bool Issuccess { get; set; }
        //}
    }
}
