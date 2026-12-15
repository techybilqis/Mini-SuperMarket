
using System;


public record Product(string Name, decimal Price);

class ProductManager
{
    Dictionary<int, Product> products = new();

    //Add a product
    public void AddProduct(int id, Product product)
    {
        products.Add(id, product);
        
        Console.WriteLine($"{product.Name} added succesfully.");
    }

    // Display all products
    public void ViewProducts()
   
    {
        products.Add(1, new("Rice", 5000m));
        products.Add(2, new("Beans", 4000m));
        products.Add(3, new("Spagh", 3000m));
        products.Add(4, new("Noodles", 2000m));

        //TODO: make a table to display the products
        Console.WriteLine("ID   PRODUCT NAME      PRICE");

        foreach (var item in products)
        {
            
            Console.WriteLine($"{item.Key}    {item.Value.Name}              {item.Value.Price}");
        }
       
    }

    //Display single product
    public Product GetProductById(int id)
    {
        return products[id];
    }

    //TODO: IMPROVE SEARCH TO RETURN THE PRODUCT ID AS WELL
    public void GetProductByName(string productName) {
        var foundItem = products.Values.FirstOrDefault(item => item.Name == productName);
        if (foundItem is not null)
        {
            Console.WriteLine($"The price of {foundItem.Name} is {foundItem.Price}");
        }
        else
        {
            Console.WriteLine($"Product '{productName}' not found.");
        }

        
    }
}



internal class Program
{

    static void Main(string[] args)
    {
        // to output naira sign
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("WELCOME TO ASHERS SUPERMARKET");
        Console.WriteLine();

        // Display available products at startup
        var productManager = new ProductManager();

        productManager.ViewProducts();

        Console.WriteLine();
        Console.WriteLine("Press 1 to Buy Products");
        Console.WriteLine("Press 2 to Lookup Product Price");
        Console.WriteLine("Press 3 to Exit");
        Console.WriteLine("Press 4 to Add Product");  //admin route
         


        int customerChoice = 0;
        while (true)

        {
            Console.Write("Select an operation: ");
            string? input = Console.ReadLine();

            if (!(int.TryParse(input, out customerChoice) && customerChoice >= 1 && customerChoice <= 4))
            {
                Console.WriteLine("Invalid entry, try again");
                break;
            }

            else
            {
                switch (customerChoice)
                {
                    case 1:
                        Console.WriteLine("Input the product Id");
                        string? id = Console.ReadLine();
                        if(int.TryParse(id,  out int inputId))
                        {
                            productManager.GetProductById(inputId);
                        }
                        else
                        {
                            Console.WriteLine("Input a valid product Id");
                        }

                        
                        break;
                    case 2:
                        Console.WriteLine("Input the product name");
                        string name = Console.ReadLine() ?? string.Empty;

                        //TODO better input validation
                        productManager.GetProductByName(name);
                        
                        break;

                }
                break;
            }
        }



    }
    
    }






    //class Cart
    //{
    //    public AggregatePrice() {
    //        Dictionary<string, decimal> prodPrice = new Dictionary<string, decimal>();
    //    }

    //    public bill()
    //    {
    //        Console.WriteLine()
    //    }
    //}



