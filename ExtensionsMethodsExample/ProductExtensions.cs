using ClassLibrary1;

namespace ExtensionsMethodsExample;

public static class ProductExtensions
{
    public static double GetDiscount(this Product product)
    {
         return product.ProductCost * product.DiscountPercentage / 100;
    }
}