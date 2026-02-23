using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @class
{
    internal class Program
    {
        public class Car
        {

            private string model;
            private string brand;
            private string color;

            public string Model
            {
                get { return model; }
                set { model = value; }
            }

            public string Brand
            {
                get { return brand; }
                set { brand = value; }
            }

            public string Color
            {
                get { return color; }
                set { color = value; }
            }


            static void Main(string[] args)
            {
                Car c1 = new Car();
                c1.Model = "Mustang";
                c1.Brand = "Ford";
                c1.Color = "Red";
                Console.WriteLine("Car Model: " + c1.Model);
                Console.WriteLine("Car Brand: " + c1.Brand);
                Console.WriteLine("Car Color: " + c1.Color);

            }
        }
    }
}
