using Microsoft.AspNetCore.Mvc;
using MinhaLojinha.Models;

namespace MinhaLojinha.Interface;

public interface IProductService
{
    public List<Product> GetAll();
    public Product Create(Product product);
    public Product Update(Product product);
}