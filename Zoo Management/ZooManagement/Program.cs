using System;
using System.Collections.Generic;

namespace ZooManagement
{
    public abstract class Animal
    {
        private string name;
        private int age;

        public string Name { get; set; }

        public int Age { get; set; }

        protected Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public abstract string MakeSound();
    }

    public class Lion : Animal
    {
        public bool IsAlpha { get; private set; }

        public Lion(string name, int age, bool isAlpha)
            : base(name, age) => IsAlpha = isAlpha;

        public override string MakeSound() => "Roar";
    }

    public class Parrot : Animal
    {
        public List<string> Vocabulary { get; private set; }

        public Parrot(string name, int age, List<string> vocabulary)
            : base(name, age) => Vocabulary = vocabulary ?? new List<string>();

        public override string MakeSound()
        {
        
            return Vocabulary.Count > 0 ? Vocabulary[0] : "Squawk";
        }
    }

    public class Snake : Animal
    {
        public bool IsVenomous { get; private set; }

        public Snake(string name, int age, bool isVenomous)
            : base(name, age) => IsVenomous = isVenomous;

        public override string MakeSound() => "Hiss";
    }

    class Program
    {
        static void Main()
        {
           
            List<Animal> zoo = new List<Animal>
            {
                new Lion("Simba", 5, true),
                new Parrot("Polly", 2, new List<string>{ "Hello", "Bye" }),
                new Snake("Nagini", 4, true)
            };

            foreach (var animal in zoo)
            {
                Console.WriteLine($"{animal.Name} says: {animal.MakeSound()}");
            }

            Console.ReadLine(); 
        }
    }
}
