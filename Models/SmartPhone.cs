namespace ConsoleApp5.Models
{
    public class SmartPhone : Product
    {
        public int Storage;

        public SmartPhone(string name, double price, int stock) : base(name, price, stock)
        {
            Console.WriteLine("SmartPhone Created");
        }

        public SmartPhone(string name, double price, int stock, int storage) : this(name, price, stock)
        {
            this.Storage = storage;
        }

    }
}
