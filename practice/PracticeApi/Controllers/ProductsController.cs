using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PracticeApi.Contracts;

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



[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private static readonly List<Product> _products = new()
    {
        new(1, "Мышь", 1200m, 15),
        new(2, "Клавиатура", 2500m, 8),
        new(3, "Монитор", 15990m, 4),
        new(4, "Наушники", 3490m, 12),
        new(5, "Микрофон", 2190m, 0),
        new(6, "Веб-камера", 1890m, 6),
        new(7, "Коврик для мыши", 499.90m, 20),
        new(8, "USB-накопитель", 790m, 10),
        new(9, "Кабель HDMI", 650m, 1),
        new(10, "Колонки", 2790m, 5)
    };

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(_products);

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var prod = _products.FirstOrDefault(x => x.Id == id);
        if (prod is null)
            return NotFound("Нет продукта йоу");
        
        return Ok(prod);
    }

    [HttpPost]
    public ActionResult<Product> CreateProduct([FromBody] CreateProductRequest req)
    {
        var nextId = _products.Count == 0 ? 1 : _products.Max(x => x.Id) + 1;
        var product = new Product(nextId, req.Name, req.Price, req.Stock);
        _products.Add(product);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Product> UpdateProduct(int id, [FromBody] UpdateProductRequest req)
    {
        var product = _products.FirstOrDefault(x => x.Id == id);
        if (product is null)
            return NotFound("Нет продукта йоу");
        
        product.Name = req.Name;
        product.Price = req.Price;
        product.Stock = req.Stock;

        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteProduct(int id)
    {
        if (_products.Find(x => x.Id == id) is null)
            return NotFound("Не найден продукт йоу");

        _products.RemoveAll(x => x.Id == id);
        return NoContent();
    }
}
