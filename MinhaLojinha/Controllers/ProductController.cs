using Microsoft.AspNetCore.Mvc;
using MinhaLojinha.Interface;
using MinhaLojinha.Models;

namespace MinhaLojinha.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    // A Controller só conhece a Interface do Service
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("All")]
    public ActionResult<List<Product>> GetAll()
    {
        var listProduct = _productService.GetAll();
        return Ok(listProduct); // Retorna 200 OK com a lista
    }

    [HttpPost("Create")]
    public ActionResult<Product> Create([FromBody] Product product)
    {
        try
        {
            // O Service faz a validação e salva no repositório
            var newProduct = _productService.Create(product);
            return Ok(newProduct);
        }
        catch (ArgumentException ex)
        {
            // Se o Service estourar o erro de validação, a Controller devolve um 400 com a sua mensagem
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("Update")]
    public ActionResult<Product> Update([FromBody] Product product)
    {
        try
        {
            var updatedProduct = _productService.Update(product);
            return Ok(updatedProduct);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}