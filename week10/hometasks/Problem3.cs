using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Animal> animals = new List<Animal>();
            Cat c1 = new Cat("Meeko");
            animals.Add(c1);
            Cat c2 = new Cat("Oreow");
            animals.Add(c2);
            Dog d1 = new Dog("Bolt");
            animals.Add(d1);
            Dog d2 = new Dog("Jack");
            animals.Add(d2);
            foreach(Animal a in animals)
            {
                Console.WriteLine("Name is " + a.getName());
                Console.WriteLine(a.toString());
                a.greets();
            }
            // demonstrating overloaded method greets
            d1.greets(d2);

        }
    }
    public class Animal
    {
        protected string Name;
        public Animal(string name)
        {
            this.Name = name;
        }
        public string getName()
        {
            return this.Name;
        }
        public virtual void greets()
        {

        }
        public virtual string toString()
        {
            return $"Animal[Name = {Name}]";
        }
    }
    public class Mamal:Animal
    {
        public Mamal(string name):base(name)
        {

        }
        public override void greets()
        {

        }
        public override string toString()
        {
             return $"Mamal[{base.ToString()}]";
        }
    }
    public class Cat : Mamal
    {
        public Cat(string name) : base(name) { }
        public override void greets()
        {
            Console.WriteLine("Meow");
        }
        public override string toString()
        {
            return$"Cat[{base.toString()}]";
        }
    }
    public class Dog : Mamal
    {
        public Dog(string name) : base(name) { }
        public override void greets()
        {
            Console.WriteLine("");
        }
        public  void greets(Dog d)
        {
            Console.WriteLine("Woooof");
        }
        public override string toString()
        {
           return $"Dog[{base.toString()}]";
        }
    }

}
