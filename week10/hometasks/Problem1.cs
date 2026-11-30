

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cylinder c1 = new Cylinder();
            c1.setHeight(10);
            c1.setRadius(10);
            double vol1 = c1.getVolume();
            Console.WriteLine("FOR CYLINDER 1");
            Console.WriteLine($"The Volume for Cylinder1 is {vol1}");
            Console.WriteLine("FOR CYLINDER 2");
            Cylinder c2 = new Cylinder(20, 15);
            double vol2 = c2.getVolume();
            Console.WriteLine($"The Volume for  cylinder2  is {vol2}");
            Console.WriteLine("FOR CYLINDER 3");
            Cylinder c3 = new Cylinder(20, 15,"Red");
            double vol3 = c2.getVolume();
            Console.WriteLine($"The Volume for Cylinder3 is {vol3}");
        }
    }
    public class Circle
    {
        private double Radius;
        private string Color;
        public Circle()
        {

        }
        public Circle(double radius)
        {
            this .Radius = radius;
        }
        public Circle(double radius, string color)
        {
            this.Radius = radius;
            this.Color = color;
        }
        public void setRadius(double radius)
        {
             this .Radius = radius;
        }
        public void setColor(string color)
        {
            this.Color=color;
        }
        public double getRadius() {
            return this.Radius;

        }
        public string getColor() 
        {
            return this.Color;
        }
        public double getArea()
        {
            double area = 4 * (3.14) * (Radius * Radius);
            return area;
        }
        public override string ToString()
        {
            return $"Circle[radius={Radius}color={Color}]";
        }

    }
    public class Cylinder: Circle
    {
        private double height = 0;
        public Cylinder()
        {

        }
        public Cylinder(double height )
        {
            this .height = height;
        }
        public Cylinder( double height, double radius)
           : base(radius)
        {
            this.height = height;

        }
        public Cylinder(double height , double radius , string color)
            :base(radius , color)
        {
            this .height =height;
        }
        public void setHeight(double height)
        {
            this.height = height;
        }
        public double getHeight()
        {
            return this.height;
        }
        public double getVolume()
        {
            double radius = getRadius();

            double volume = 3.14 *( radius * radius) * height;
            return volume;
        }
    }
}
