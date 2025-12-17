using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericClass
{

    class Apple //Apple Class
    {
        public string Color { get; set; }
    }

    class Orange //Orange Class
    {
        public string Taste { get; set; }
    }

    class Box<T>//Generic Class (Box Class), 👉 এখানে T = যেকোনো টাইপ (Apple, Orange, int, string ইত্যাদি)
    {
        public T Item { get; set; }
        //public(public) string(T) Color(Item) { get; set; } ({ get; set; })

        public void ShowItem()
        {
            Console.WriteLine(Item.ToString());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Apple Box
            Apple appleObj = new Apple();
            appleObj.Color = "Red";

            Box<Apple> appleBox = new Box<Apple>();
            appleBox.Item = appleObj;

            Console.WriteLine("Apple Box : ");
            Console.WriteLine("Apple Color : " + appleBox.Item.Color);


            // Orange Box
            Orange orangeObj = new Orange();
            orangeObj.Taste = "Sweet";

            Box<Orange> orangeBox = new Box<Orange>();
            orangeBox.Item = orangeObj;

            Console.WriteLine("------------------");
            Console.WriteLine("Orange Box:");
            Console.WriteLine("Orange Taste: " + orangeBox.Item.Taste);

            Console.ReadLine();





            //Or (Anonymous Object With Value)
            /*
            // Apple Box
            Box<Apple> appleBox = new Box<Apple>();
            appleBox.Item = new Apple { Color = "Red" };

            Console.WriteLine("Apple Box : ");
            Console.WriteLine("Apple Color : " + appleBox.Item.Color);

            Console.WriteLine("------------------");

            // Orange Box
            Box<Orange> orangeBox = new Box<Orange>();
            orangeBox.Item = new Orange { Taste = "Sweet" };

            Console.WriteLine("Orange Box:");
            Console.WriteLine("Orange Taste: " + orangeBox.Item.Taste);

            Console.ReadLine();
            */
        }
    }
}
