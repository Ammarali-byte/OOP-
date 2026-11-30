using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Shape> shapes = new List<Shape>();
            while(true)
            {
                Console.Clear();
                Console.WriteLine("====== Add Shapes=====");
                Console.WriteLine("1-Add Square");
                Console.WriteLine("2-Add Rectangle");
                Console.WriteLine("3-Add Circle");
                Console.WriteLine("4-Show Areas of shapes");
                Console.WriteLine("0-Exit");
                Console.WriteLine("Enter Your Option ");
                string option = Console.ReadLine();
                if (option == "1")
                {
                    Console.WriteLine("Enter the side  of Square");
                    double side = double.Parse(Console.ReadLine());
                    Shape s1 = new Square(side);
                    shapes.Add(s1);
                }
                else if (option == "2")
                {
                    Console.WriteLine("Enter the length  of Rectangle");
                    double len = double.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the width  of Rectangle");
                    double width = double.Parse(Console.ReadLine());
                    Shape s1 = new Rectangle(width, len);
                    shapes.Add(s1);
                }
                else if (option == "3")
                {
                    Console.WriteLine("Enter the radius of circle");
                    double r = double.Parse(Console.ReadLine());
                    Shape s1 = new Circle(r);
                    shapes.Add(s1);
                }
                else if (option == "4")
                {
                    foreach(Shape s in shapes)
                    {
                        Console.WriteLine("The Area of Shape is "+ s.getArea());
                    }
                    Console.ReadKey();
                }
                else if (option == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Option ");
                    return;
                }
            }
            Console.ReadKey();
        }
    }
    public class Shape
    {
        public virtual double getArea()
        {
            return 0;
        }
    }
    public class Square:Shape
    {
        public double side;
        public Square( double length)
            
        {
            side = length;
        }
        public override double getArea()
        {
            return (side * side);
        }
    }
    public class Rectangle : Shape
    {
        public double width;
        public double height;
        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }
        public override double getArea()
        {
            return (width * height);
        }
    }
    public class Circle : Shape
    {
        public double radius;
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override double getArea()
        {
            return (2 * (Math.PI * (radius * radius)));
        }
    }
}
