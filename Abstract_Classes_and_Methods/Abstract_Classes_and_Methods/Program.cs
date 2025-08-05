using System;
using System.Collections.Generic;

namespace ShapeAreaCalculator
{
    // Abstract base class
    abstract class Shape
    {
        public abstract double GetArea();

        
        public virtual string GetName()
        {
            return this.GetType().Name;
        }
    }

    // Derived class: Circle
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Derived class: Rectangle
    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine(" OOP : Abstract Classes and Area Calculation\n");

            
            Shape circle = new Circle(5.0);       
            Shape rectangle = new Rectangle(4.0, 6.0); 

            
            List<Shape> shapes = new List<Shape> { circle, rectangle };

            
            foreach (Shape shape in shapes)
            {
                Console.WriteLine($"{shape.GetName()} Area: {shape.GetArea():F2}");
            }

            Console.WriteLine("\n Area calculation complete.");
        }
    }
}
