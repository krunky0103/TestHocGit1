using System;
using System.Collections.Generic;   
using System.Linq;



public class ProductManager<T>: IProductRepository <T>
{ private List<Product<T>> products = new List<Product<T>>();
  public void AddProduct (Product <T> product)
    {
        if ( (products.Any (p => p.Id!.Equals(product.Id)))) 
            throw new Exception ("Lỗi, sản phẩm đã tồn tại.");
        products.Add(product);
    }
    public void RemoveProduct(T id)
    { 
        var product = products.FirstOrDefault (p => p.Id!.Equals(id));
        if (product == null)
        {
            throw new Exception("Sản phẩm không tồn tại.");
        }
        products.Remove(product);


    }
    public Product<T>? FindProduct(Func<Product<T>, bool> predicate)
    {
        return products.FirstOrDefault(predicate);
    }
    public List<Product<T>> FilterByCategory(string category)
    {
        return products
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    public double AveragePrice()
    {
        if (products.Count == 0)
        {
            throw new Exception("Không có sản phẩm để tính giá trung bình.");
        }
        return products.Average(p => p.Price);
    }
    public List<Product<T>> GetAll()
    {
        return products;
    }


}
