using System.Text;

namespace ConsoleApp5.Models
{
    public class Product
    {
        public string Name;
        public string Description;
        public double Price;
        public int Stock;

        public Product(string name, double price, int stock)
        {
            this.Name = CustomToUpper(name);
            this.Price = ApplyDiscount(price);
            this.Stock = stock;

            Console.WriteLine("Product created");
        }


        public double ApplyDiscount(double price)
        {
            return price * 0.85;
        }

        public string CustomToUpper(string str)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < str.Length; i++)
            {
                sb.Append(Char.ToUpper(str[i]));
            }

            return sb.ToString();
        }

        public void Sell()
        {
            if (Stock > 0)
            {
                //Stock--;
                Console.WriteLine($"Məhsul satıldı. Anbarda {--Stock} ədəd qaldı"); //stocku burada birbaşa azaldıb göstərmək yerinə əvvəlki sətirdə 1 vahid azaldılıb çap edərkən təkcə sayı çap etmək də olardı
            }
            else
            {
                Console.WriteLine("Məhsul tapilmadi");
            }
        }

    }
}
