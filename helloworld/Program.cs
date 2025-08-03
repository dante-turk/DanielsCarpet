using System.Collections;
using System.Reflection.Metadata.Ecma335;
namespace DanielsCarpet
{
    public class Sale
    {
        public string Customer_Name { get; set; }
        public List<double> Measurements { get; set; }
        public Carpet Carpet_Type { get; set; }
        public Boolean Installation { get; set; }
        public Boolean Padding { get; set; }

        public Sale(string customer_name, List<double> measurements, Carpet carpet_type, Boolean installation, Boolean padding)
        {
            Customer_Name = customer_name;
            Measurements = measurements;
            Carpet_Type = carpet_type;
            Installation = installation;
            Padding = padding;
        }
        public static double Calculate_Total(Sale sale)
        {
            double value = 0;
            if (sale.Installation)
            {
                sale.Padding = false;
            }
            if (sale.Padding)
            {

                sale.Carpet_Type.Price += 4.0;
            }
            for (int i = 0; i < sale.Measurements.Count; i++)
            {
                value += ((sale.Measurements[i] * 12) / 9) * sale.Carpet_Type.Price;
            }
            if (sale.Installation)
            {
                return value * 2;
            }
            return value;
        }
    }
    public class Carpet
    {
        public string Name { get; set; }

        public string Brand { get; set; }
        public double Price { get; set; }

        public double Stock { get; set; }

        public Boolean Commercial { get; set; }
        public Carpet(string name, string brand, double price, double stock, Boolean commercial)
        {
            Name = name;
            Brand = brand;
            Price = price; //per yard
            Stock = stock; //in feet
            Commercial = commercial;
        }
        public static string Return_Properties(Carpet carpet)
        {
            return carpet.Name + "\n" + carpet.Brand + "\n" + carpet.Price + "\n" + carpet.Stock;
        }
    }
    public class Operation
    {
        public static void Main(String[] args)
        {
            Carpet pecan = new Carpet("Pecan", "Uplink", 10.99, 20, true);
            Sale job = new Sale("David", new List<double> {18, 19}, pecan, false, true);
            Console.WriteLine(Sale.Calculate_Total(job));
        }
    }
}