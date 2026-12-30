using System;
using SandboxProject;

namespace SandboxProject
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Welcome to Mad Libs!");
            Console.WriteLine("Please select a Mad Lib to play: \n 1. Mad Lib 1 \n 2. Mad Lib 2 \n 3. Mad Lib 3");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                MadLib1.Main();
            }
            else if (choice == "2")
            {
                MadLib2.Main();
            }
            else if (choice == "3")
            {
                MadLib3.Main();
            }
            else
            {
                            ChoiceError.Run();
            }
        }
    }
}
