using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using poo_challenge.Exceptions;

namespace poo_challenge.Models
{
    public abstract class Smartphone
    {
        private readonly string _model;
        private readonly string _imei;
        private readonly int _memory;
        public string? Number { get; set; }
        public string Model => _model;
        public string IMEI => _imei;
        public int Memory => _memory;


        protected Smartphone(string model, string imei, int memory)
        {
            _model = model;
            _imei = imei;
            _memory = memory;
        }

        protected Smartphone(string model, string imei, int memory, string number)
        {
            _model = model;
            _imei = imei;
            _memory = memory;
            Number = number;
        }

        public void MakeCall()
        {
            try
            {
                if (string.IsNullOrEmpty(Number))
                {
                    throw new SmartphoneInvalidNumberException();
                }

                Console.WriteLine($"Number {Number} is making a call...");
            }
            catch (SmartphoneInvalidNumberException e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public void ReceiveCall()
        {
            try
            {
                if (string.IsNullOrEmpty(Number))
                {
                    throw new SmartphoneInvalidNumberException();
                }

                Console.WriteLine($"Number {Number} is receiving a call...");
            }
            catch (SmartphoneInvalidNumberException e)
            {
                Console.WriteLine(e.Message);
            }
        }
        abstract public void InstallApp(string name);
    }
}