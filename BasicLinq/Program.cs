using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Khởi tạo đối tượng ProductManager, Id dùng kiểu int
        IProductRepository<int> manager = new ProductManager<int>();

        try
        {
            //a. Thêm 3–5 sản phẩm với Category khác nhau
            
            manager.AddProduct(new Product<int> { Id = 102, Name = "Điện thoại", Price = 2000000, Category = "Điện tử" });
            manager.AddProduct(new Product<int> { Id = 201, Name = "Bàn", Price = 1200000, Category = "Nội thất" });
            manager.AddProduct(new Product<int> { Id = 301, Name = "Quạt", Price = 500000, Category = "Phụ kiện" });
            manager.AddProduct(new Product<int> { Id = 401, Name = "Sách", Price = 200000, Category = "Sách" });

            //b. Hiển thị toàn bộ danh sách sản phẩm
            Console.WriteLine("DANH SÁCH SẢN PHẨM:");
            manager.GetAll().ForEach(sp => Console.WriteLine(sp));

            //c. Tìm sản phẩm theo điều kiện (giá > 1000000)
            var spTim = manager.FindProduct(sp => sp.Price > 1000000);
            Console.WriteLine("SẢN PHẨM GIÁ >1M");
            Console.WriteLine(spTim != null ? spTim.ToString() : "Không tìm thấy sản phẩm phù hợp");

            //d. Lọc sản phẩm theo Category "Điện tử"
            Console.Write("\nNhập Category cần lọc: ");
            string CategoryLoc = Console.ReadLine();

            Console.WriteLine($"SẢN PHẨM TRONG NHÓM: {CategoryLoc}");
            var filtered = manager.FilterByCategory(CategoryLoc);

            if (filtered.Count > 0)
                filtered.ForEach(sp => Console.WriteLine(sp));
            else
                Console.WriteLine("Không tìm thấy sản phẩm");


           //e. Tính giá trung bình
            Console.WriteLine($"GIÁ TRUNG BÌNH: {manager.AveragePrice():giatien} VNĐ");

            //f. Xóa sản phẩm theo Id 
            Console.Write("\nNhập ID sản phẩm cần xóa:");
            if (int.TryParse(Console.ReadLine(), out int idxoa))
            {
                manager.RemoveProduct(idxoa);
                Console.WriteLine($" DANH SÁCH SAU KHI XÓA ID = {idxoa}");
                manager.GetAll().ForEach(sp => Console.WriteLine(sp));
            }
            else
            {
                Console.WriteLine("ID không tồn tại");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Lỗi: " + ex.Message);
        }

      
    }
}

