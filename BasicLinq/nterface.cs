using System;
using System.Collections.Generic;

public interface IProductRepository<T>
{
    void AddProduct(Product<T> product);
    void RemoveProduct(T id);
    Product<T>? FindProduct(Func<Product<T>, bool> predicate);
    List<Product<T>> FilterByCategory(string category);
    double AveragePrice();
    List<Product<T>> GetAll();
}