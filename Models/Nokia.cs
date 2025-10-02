using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_challenge.Models
{
    public class Nokia : Smartphone
    {
        public Nokia(string model, string imei, int memory) : base(model, imei, memory) { }

        public Nokia(string model, string imei, int memory, string number) : base(model, imei, memory, number) { }

        public override void InstallApp(string name)
        {
            Console.WriteLine($"Installing app \"{name}\" on Nokia");
        }
    }
}