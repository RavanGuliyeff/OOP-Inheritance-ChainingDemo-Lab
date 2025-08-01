namespace ConsoleApp5.Models
{
    public class TV : Product
    {
        public double ScreenSize;

        public TV(string name, double price, int stock) : base(name, price, stock)
        {
            Console.WriteLine("TV created");
        }

        public TV(string name, double price, int stock, double screenSize) : this(name, price, stock)
        {
            this.ScreenSize = screenSize;
        }
    }
}
