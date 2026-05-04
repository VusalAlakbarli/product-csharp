class Program
{
    static void Main()
    {
        ProductDatabase db = new ProductDatabase();

        
        Pradact p1 = new Pradact("Koynek", "Ag", 100, "M");
        Pradact p2 = new Pradact("Pepsi", "Goy", 5, "2L", new DateTime(2026, 05, 20));

        db.AddProduct(p1);
        db.AddProduct(p2);

        db.PrintAll();

        db.UpdateProductCount("Koynek", 50);
        db.Search("Pepsi");

        db.RemoveProduct("Pepsi");
        db.PrintAll();
    }
}
