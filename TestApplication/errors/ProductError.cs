

using TestApplication.ApplicationLayer.abstractions;

namespace TestApplication.errors;

public class ProductError
{
    public static Error productExist = new Error("Shop.Exist", "Usthis shop is exist already ");
    public static Error productNotExist = new Error("product.NotExist", "Usthis product is Not exist  ");

}
