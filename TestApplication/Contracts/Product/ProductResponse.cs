namespace TestApplication.Contracts.Product;

public record ProductResponse
(
    int id,
    string Name,
    string Description,    
       bool hasDiscount,
    decimal price,
    string image,
     string ImageUrl
    );
