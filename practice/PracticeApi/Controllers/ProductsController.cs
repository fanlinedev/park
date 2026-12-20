using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PracticeApi.Contracts;
using PracticeApi.Services;

namespace PracticeApi.Controllers;

public class Product
{
    public int Id {get; set;}
    
    public string Name {get; set;} = string.Empty;

    public decimal Price {get; set;}

    public int Stock {get; set;}

    public Product(int id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }
}

public class Stats
{
    public int totalCount {get; set;}
    public int totalStock {get; set;}
    public decimal avgPrice {get; set;}
    public decimal maxPrice {get;set;}

    public Stats(int totalcount, int totalstock, decimal avgprice, decimal maxprice)
    {
        totalCount = totalcount;
        totalStock = totalstock;
        avgPrice = avgprice;
        maxPrice = maxprice;
    }
}



[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(_service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var prod = _service.GetById(id);
        if (prod is null)
            return NotFound("Нет продукта йоу");
        
        return Ok(prod);
    }

    [HttpPost]
    public ActionResult<Product> CreateProduct([FromBody] CreateProductRequest req)
    {
        var product = _service.CreateProduct(req.Name,req.Price,req.Stock);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Product> UpdateProduct(int id, [FromBody] UpdateProductRequest req)
    {
        var product = _service.UpdateProduct(id,req.Name,req.Price,req.Stock);

        if (product is null)
            return NotFound("Нет продукта йоу");

        return Ok(product);
    }

    [HttpPost("{id:int}/buy")]
    public ActionResult<Product> BuyProduct(int id, [FromBody] BuyProductRequest req)
    {
        var product = _service.BuyProduct(id,req.Quantity);
        return product.Status switch
        {
            BuyProductStatus.Success => Ok(product.Product),
            BuyProductStatus.ProductNotFound => NotFound("Нет продукта йоу"),
            BuyProductStatus.InvalidQuantity => BadRequest("Кол-во меньше или равно 0"),
            BuyProductStatus.InsufficientStock => Conflict("Нету столько товара"),
            _ => StatusCode(500)
        };
    }

    [HttpGet("stats")]
    public ActionResult<Stats> StatsProduct()
    {
        var stats = _service.StatsProduct();
        return Ok(stats);
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteProduct(int id)
    {
        bool del = _service.DeleteProduct(id);
        
        if (!del)
            return NotFound("Не найден продукт йоу");

        return NoContent();
    }
}
