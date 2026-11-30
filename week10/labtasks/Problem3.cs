using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Interest obj = new Interest();
            double int1 = obj.TrueBankMethod(5000, 0.10);
            double int2 = obj.TrueBankMethod(5000, 0.10, "Prime");
            Console.WriteLine("Normal interest for a holder: $" + int1);

            Console.WriteLine("Prime interest for a holder: $" + int2);
        }
    }
    public class Interest
    {
        public double TrueBankMethod(double amount , double rate)
        {
            return (amount + (amount * rate));
        }
        public double TrueBankMethod(double amount, double rate,string HolderType)
        {
            return (amount + (amount * rate) + 2000);
        }
    }

}
