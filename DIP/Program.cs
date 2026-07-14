using System;
using System.Collections.Generic;

namespace DIP
{
    public interface IProductRepository
    {
        List<string> GetProducts();
    }

    // Module cấp thấp 
    public class SqlProductRepository : IProductRepository
    {
        public List<string> GetProducts()
        {
            // Giả lập kết nối DB và lấy dữ liệu
            return new List<string> { "Laptop Gaming", "Bàn phím cơ", "Chuột không dây" };
        }
    }

    // Module cấp cao
    // KHÔNG phụ thuộc vào SqlProductRepository, Chỉ phụ thuộc vào IProductRepository
    public class ProductService 
    {
        private readonly IProductRepository _repository;

        // Yêu cầu truyền dependency qua Constructor
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public void PrintAllProducts()
        {
            var products = _repository.GetProducts();
            Console.WriteLine("--- DANH SÁCH SẢN PHẨM ---");
            foreach (var p in products)
            {
                Console.WriteLine($"- {p}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Khởi tạo module cấp thấp cụ thể
            IProductRepository dbRepository = new SqlProductRepository();

            //Inject module cấp thấp vào module cấp cao
            ProductService service = new ProductService(dbRepository);

            service.PrintAllProducts();
        }
    }
}