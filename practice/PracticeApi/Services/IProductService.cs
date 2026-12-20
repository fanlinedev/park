using PracticeApi.Controllers;
namespace PracticeApi.Services;

public interface IProductService
{
    IReadOnlyCollection<Product> GetAll();

    Product? GetById(int id);

    Product CreateProduct(string name, decimal price, int stock);

    Product? UpdateProduct(int id, string name, decimal price, int stock);

    BuyProductResult BuyProduct(int id, int quantity);

    Stats StatsProduct();

    bool DeleteProduct(int id);
}
