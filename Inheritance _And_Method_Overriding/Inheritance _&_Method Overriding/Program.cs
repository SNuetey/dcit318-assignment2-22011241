using System;
using System.Collections.Generic;

namespace OOPDemo
{
    // Base class
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    // Derived class - Dog
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    // Derived class - Cat
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine(" Object-Oriented Programming : Inheritance and Method Overriding\n");

            // Create instances of each class
            Animal genericAnimal = new Animal();
            Animal dog = new Dog(); 
            Animal cat = new Cat(); 

            // Store in a list to demonstrate polymorphism
            List<Animal> animals = new List<Animal> { genericAnimal, dog, cat };

            foreach (Animal animal in animals)
            {
                Console.Write($"{animal.GetType().Name} says: ");
                animal.MakeSound();
            }

            Console.WriteLine("\n  Complete.");
        }
    }
}
