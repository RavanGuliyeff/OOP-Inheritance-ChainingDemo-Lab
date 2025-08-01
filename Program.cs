using ConsoleApp5.Models;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; //Konsolda Azərbaycanca hərfləri düzgün görmək üçündür. Zəruri deyil 

            Product product = new Product("Guldan", 5, 10);
            Console.WriteLine(product.Name);

            SmartPhone phone = new SmartPhone("Iphone 13", 1300, 6, 128);
            Console.WriteLine(phone.Storage);

            TV tv = new TV("Honor", 1200, 51);

            phone.Sell();
            phone.Sell();
            phone.Sell();
            phone.Sell();
            phone.Sell();
            phone.Sell();
            phone.Sell();
            phone.Sell();

        }
    }
}
