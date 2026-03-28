namespace G_NET_27_Advacned_02
{
    internal class Program
    {
        static void Main(string[] args)
        {


            List<Product> catalog = new()
            {

                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },





            };

            #region Task01
            //Console.WriteLine("--- Electronics —");
            //List<Product> li = SearchProducts(catalog, P => P.Category == "Electronics");

            //foreach (var item in li)
            //{
            //    Console.WriteLine($"{item.Name}-${item.Price}(Stok:{item.Stock})");
            //}
            //Console.WriteLine();
            //Console.WriteLine("--- Under 50 --- ");
            //List<Product> li02 = SearchProducts(catalog, P => P.Price < 100);

            //foreach (var item in li02)
            //{
            //    Console.WriteLine($"{item.Name}-${item.Price}(Stok:{item.Stock})");
            //}

            //Console.WriteLine();
            //Console.WriteLine("--- Stock Greater than 0 --- ");
            //List<Product> li03 = SearchProducts(catalog, P => P.Stock > 0);

            //foreach (var item in li03)
            //{
            //    Console.WriteLine($"{item.Name}-${item.Price}(Stok:{item.Stock})");
            //}

            //Console.WriteLine();
            //Console.WriteLine("--- . Clothing products under $100--- ");
            //List<Product> li04 = SearchProducts(catalog, P => P.Category == "Clothing" && P.Price < 100);

            //foreach (var item in li04)
            //{
            //    Console.WriteLine($"{item.Name}-${item.Price}(Stok:{item.Stock})");
            //}

            #endregion


        }

        #region SearchProducts Method
        //public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        //{
        //    List<Product> result = new();
        //    foreach (Product product in products)
        //    {
        //        if (filter(product))
        //        {
        //            result.Add(product);
        //        }
        //    }
        //    return result;

        //}
        #endregion

    }
}
