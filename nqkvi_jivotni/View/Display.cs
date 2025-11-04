using nqkvi_jivotni.Controller;
using nqkvi_jivotni.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nqkvi_jivotni.View
{
    public class Display
    {
        AnimalController controller;
        public Display()
        {
            Commands();
        }
        public void Commands()
        {
            Console.WriteLine("Enter clinic name:");
            string name = Console.ReadLine();
            controller = new AnimalController(name);
            Console.WriteLine("1. Add owner");
            Console.WriteLine("2. Register dog");
            Console.WriteLine("3. Register cat");
            Console.WriteLine("4. List all animals");
            Console.WriteLine("5. List all animals by owner");
            Console.WriteLine("6. All animals make sound");
            Console.WriteLine("7. Exit");
            Console.WriteLine("Command:");
            string[] input = Console.ReadLine().Split(' ').ToArray();
            while (input[0] != "7")
            {
                switch (input[0])
                {
                    case "1":
                        Console.WriteLine(controller.AddOwner(input[1], input[2]));
                        break;
                    case "2":
                        Console.WriteLine(controller.RegisterDog(input[1], input[2], input[3], int.Parse(input[4]), input[5]));
                        break;
                    case "3":
                        Console.WriteLine(controller.RegisterCat(input[1], input[2], input[3], int.Parse(input[4])));
                        break;
                    case "4":
                        Console.Write(controller.ListAllAnimals());
                        break;
                    case "5":
                        Console.Write(controller.ListAllAnimalsByOwner(input[1]));
                        break;
                    case "6":
                        Console.WriteLine(controller.MakeAllSound());
                        break;
                }
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add owner");
                Console.WriteLine("2. Register dog");
                Console.WriteLine("3. Register cat");
                Console.WriteLine("4. List all animals");
                Console.WriteLine("5. List all animals by owner");
                Console.WriteLine("6. All animals make sound");
                Console.WriteLine("7. Exit");
                Console.WriteLine("Command:");
                input = Console.ReadLine().Split(' ').ToArray();
            }
        }
    }
}
