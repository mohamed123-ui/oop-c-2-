using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop2
{
    internal class bankAccount
    {
        private string name;
        public int accountNumber;
        private decimal balance;
        public string Name
        {
            get { return name; }
            set {
                if (string.IsNullOrWhiteSpace(value)||value.Length < 3){
                    Console.WriteLine("erroe ");
                }
                name = value;
            }
        }

    }
}
