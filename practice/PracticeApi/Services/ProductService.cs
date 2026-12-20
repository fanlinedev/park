using PracticeApi.Controllers;


namespace PracticeApi.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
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

    public IReadOnlyCollection<Product> GetAll()
    {
        return _products;
    }

    public Product? GetById(int id)
    {
        var prod = _products.FirstOrDefault(x => x.Id == id);

        return prod is null ? null : prod;
    }

    public Product CreateProduct(string name, decimal price, int stock)
    {
        var nextId = _products.Count == 0 ? 1 : _products.Max(x => x.Id) + 1;
        var product = new Product(nextId, name, price, stock);
        _products.Add(product);

        return product;
    }

    public Product? UpdateProduct(int id, string name, decimal price, int stock)
    {
        var product = _products.FirstOrDefault(x => x.Id == id);
        if (product is null)
            return null;
        
        product.Name = name;
        product.Price = price;
        product.Stock = stock;

        return product;
    }

    public BuyProductResult BuyProduct(int id, int quantity)
    {
        if (quantity <= 0)
            return new(BuyProductStatus.InvalidQuantity, null);

        var prod = _products.FirstOrDefault(x => x.Id == id);
        if (prod is null) 
            return new(BuyProductStatus.ProductNotFound, null);
        
        if (quantity > prod.Stock)
            return new(BuyProductStatus.InsufficientStock, prod);
        

        prod.Stock -= quantity;

        return new(BuyProductStatus.Success, prod);
    }

    public Stats StatsProduct()
    {
        int totalStock = 0;
        decimal totalPrice = 0;
        decimal maxPrice = 0;
        if (_products.Count() == 0)
            return new(0,0,0,0);
        
        foreach (var prod in _products)
        {
            totalStock += prod.Stock;
            totalPrice += prod.Price;
            if (maxPrice < prod.Price)
                maxPrice = prod.Price; 
        }

        decimal avgPrice = totalPrice / _products.Count();

        return new(_products.Count(), totalStock, avgPrice, maxPrice);
    }

    public bool DeleteProduct(int id)
    {
        if (_products.Find(x => x.Id == id) is null)
            return false;

        _products.RemoveAll(x => x.Id == id);
        return true;
    }
}
