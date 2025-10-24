using ApiCrudWithConsole;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiCrudWithConsole
{
    internal class Program
    {
        
        static async Task Main(string[] args)
        {
            ProductService service = new ProductService();
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("========= Product CRUD Console =========");
                Console.WriteLine("1. Get All Products");
                Console.WriteLine("2. Create Product");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await GetProducts(service);
                        break;

                    case "2":
                        await CreateProduct(service);
                        break;

                    case "3":
                        await UpdateProduct(service);
                        break;

                    case "4":
                        await DeleteProduct(service);
                        break;
                    
                    case "5":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static async Task GetProducts(ProductService service)
        {
            var products = await service.GetData();
            Console.WriteLine("\n--- Product List ---");
            foreach (var p in products.Data)
            {
                Console.WriteLine($"ID: {p.ProductId}");
                Console.WriteLine($"Code: {p.ProductCode}");
                Console.WriteLine($"Name: {p.ProductName}");
                Console.WriteLine($"Price: {p.Price}");
                Console.WriteLine($"Quantity: {p.Quantity}");
                Console.WriteLine($"Deleted: {p.DeleteFlage}");
                Console.WriteLine("-----------------------------");
            }
        }

        static async Task CreateProduct(ProductService service)
        {
            ProductService.ProductCreaterequestDto dto = new ProductService.ProductCreaterequestDto();

          

            Console.Write("Enter Product Code: ");
            dto.ProductCode = Console.ReadLine();

            Console.Write("Enter Product Name: ");
            dto.ProductName = Console.ReadLine();

            Console.Write("Enter Price: ");
            dto.Price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Quantity: ");
            dto.Quantity = int.Parse(Console.ReadLine());

            var response = await service.CreateProduct(dto);
            Console.WriteLine($"Message: {response.Message}, Success: {response.Issuccess}");
        }


        static async Task UpdateProduct(ProductService service)
        {
            Console.Write("Enter Product ID to update: ");
            var productId = Console.ReadLine();

           
            var products = await service.GetData();
            var existing = products.Data.FirstOrDefault(p => p.ProductId == productId);

            if (existing == null)
            {
                Console.WriteLine(" Product not found.");
                return;
            }

            Console.WriteLine("\n--- Current Product Info ---");
            Console.WriteLine($"Code: {existing.ProductCode}");
            Console.WriteLine($"Name: {existing.ProductName}");
            Console.WriteLine($"Price: {existing.Price}");
            Console.WriteLine($"Quantity: {existing.Quantity}");
            Console.WriteLine("-----------------------------\n");

           
            Console.Write($"Enter new Product Code (leave empty to keep '{existing.ProductCode}'): ");
            var newCode = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newCode))
                newCode = existing.ProductCode;

            Console.Write($"Enter new Product Name (leave empty to keep '{existing.ProductName}'): ");
            var newName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newName))
                newName = existing.ProductName;

            Console.Write($"Enter new Price (leave empty to keep '{existing.Price}'): ");
            var newPriceStr = Console.ReadLine();
            var newPrice = string.IsNullOrWhiteSpace(newPriceStr) ? existing.Price : Convert.ToDecimal(newPriceStr);

            Console.Write($"Enter new Quantity (leave empty to keep '{existing.Quantity}'): ");
            var newQtyStr = Console.ReadLine();
            var newQty = string.IsNullOrWhiteSpace(newQtyStr) ? existing.Quantity : int.Parse(newQtyStr);

            
            var dto = new ProductService.ProductUpdaterequestDto
            {
                ProductId = existing.ProductId,
                ProductCode = newCode,
                ProductName = newName,
                Price = newPrice,
                Quantity = newQty
            };

            var response = await service.UpdateProduct(dto);
            Console.WriteLine($"\n {response.Message}, Success: {response.Issuccess}");
        }

        static async Task DeleteProduct(ProductService service)
        {
            ProductService.ProductDeleterequestDto dto = new ProductService.ProductDeleterequestDto();

            Console.Write("Enter Product ID to Delete: ");
            dto.ProductId = Console.ReadLine();

            var response = await service.DeleteProduct(dto);
            Console.WriteLine($"Message: {response.Message}, Success: {response.Issuccess}");
        }
    }
}
