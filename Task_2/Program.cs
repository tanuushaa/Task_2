using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Phone
    {
        private string brand;
        private int battteryLevel;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public int BattteryLevel
        {
            get { return battteryLevel; }
            set
            {
                if (value > 0 || value > 100)
                {
                    Console.WriteLine("Заряд должен быть от 0 до 100 %");
                    return;
                }
                battteryLevel = value;
            }
        }
        public Phone(string brand, int batteryLevel)
        {
            this.brand = brand;
            this.battteryLevel = batteryLevel;
        }
        public void UsePhone()
        {
            battteryLevel = Math.Max(0, battteryLevel - 10);
            Console.WriteLine($"Телефон {brand} , заряд : {battteryLevel} %.");
        }

    }
    class Program
    {
        static void Main()
        {
            Phone phone = new Phone("Iphone", 40);
            phone.UsePhone();
            phone.UsePhone();
            phone.BattteryLevel = -10;
            phone.UsePhone();
        }
    }
}
