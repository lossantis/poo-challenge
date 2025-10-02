using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_challenge.Exceptions
{
    public class SmartphoneInvalidNumberException : Exception
    {
        private string _MESSAGE = "Needs a valid number to make or receive a call...";

        public override string Message => _MESSAGE;
    }
}