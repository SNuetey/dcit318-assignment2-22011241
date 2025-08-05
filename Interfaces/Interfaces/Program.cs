using System;
using System.Collections.Generic;

namespace Interface
{
    
    interface IMovable
    {
        void Move();
    }

    
    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine(" Car is moving");
        }
    }

    // Implementing class: Bicycle
    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine(" Bicycle is moving");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine(" Interface : Movable Vehicles\n");

            
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();

            
            List<IMovable> movables = new List<IMovable> { car, bicycle };

            // Call Move on each
            foreach (IMovable movable in movables)
            {
                movable.Move();
            }

            Console.WriteLine("\n Movement simulation complete.");
        }
    }
}
