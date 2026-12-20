using PracticeApi.Controllers;
namespace PracticeApi.Services;


public enum BuyProductStatus
{
    Success,
    ProductNotFound,
    InsufficientStock,
    InvalidQuantity
}

public sealed record BuyProductResult(BuyProductStatus Status, Product? Product);