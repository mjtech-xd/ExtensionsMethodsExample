using ClassLibrary1;

namespace ExtensionsMethodsExample;

class Program
{
    static void Main()
    {
        //create object
        Product p = new Product()
        {
            ProductCost = 1000,
            DiscountPercentage = 15
        };
        //call the extension
        Console.WriteLine(p.GetDiscount());
        Console.ReadKey();
    }
}