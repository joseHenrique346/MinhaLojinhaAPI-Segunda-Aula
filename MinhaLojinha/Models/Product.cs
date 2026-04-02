namespace MinhaLojinha.Models;

public class Product
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string? Category { get; set;}
    public string? Brand { get; set; }

    public Product() { }
    
    public Product(long id, string name, string? category, string? brand)
    {
        Id = id;
        Name = name;
        Category = category;
        Brand = brand;
    }
}