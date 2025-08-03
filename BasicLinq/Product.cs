public class Product <T>
{
    public T Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public override string ToString()
    {
        return $"ID: {Id}, Tên: {Name}, Giá: {Price:N0} VNĐ, Nhóm: {Category}";
    }

}