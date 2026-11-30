using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Interest> interests = new List<Interest>();
            Interest i1 = new Interest();
            interests.Add(i1);
            Interest i2 = new SimpleInterst();
            interests.Add(i2);
            Interest i3 = new FixedInterst();
            interests.Add(i3);
            foreach(Interest i in interests)
            {
                double cal = i.TrueBankMethod(5000, 0.10);
                Console.WriteLine("The Interst for Account is " + cal);
            }

        }
    }
    public class Interest
    {
        public virtual double TrueBankMethod(double amount, double rate)
        {
            return (amount + (amount * rate));
        }
        
    }
    public class SimpleInterst : Interest
    {
        public override double TrueBankMethod(double amount, double rate)
        {
            return (amount + (amount * rate) + 1000);
        }
    }
    public class FixedInterst : Interest
    {
        public override double TrueBankMethod(double amount, double rate)
        {
            return (amount + (amount * rate) + 1500);
        }
    }

}
