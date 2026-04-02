using MinhaLojinha.Interface;
using MinhaLojinha.Models;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public List<Product> GetAll()
    {
        List<Product> listProduct = _productRepository.GetAll();
        return listProduct;
    }
    public Product Create(Product product)
    {
        if (product == null)
            throw new ArgumentException("Produto precisa ser informado");

        Product newProduct = _productRepository.Create(product);
        return newProduct;
    }
    public Product Update(Product product)
    {
        Product productToUpdate = _productRepository.GetById(product.Id);

        if (productToUpdate == null)
            throw new ArgumentException("O produto não existe");

        product = _productRepository.Update(product);
        return product;
    }
}