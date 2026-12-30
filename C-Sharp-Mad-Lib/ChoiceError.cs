using System;
using SandboxProject;

namespace SandboxProject
{
    public static class ChoiceError
    {
        public static void Run()
        {
            Console.WriteLine("Sorry, we do not have that Mad Lib # right now. Please type 1, 2, or 3 to select a Mad Lib or try again later. Type EXIT to quit.");
            string choice2 = Console.ReadLine();
            if (choice2 == "1")
            {
                MadLib1.Main();
            }
            else if (choice2 == "2")
            {
                MadLib2.Main();
            }
            else if (choice2 == "3")
            {
                MadLib3.Main();
            }
            else if (choice2.ToUpper() == "EXIT")
            {
                Console.WriteLine("Thanks for playing!");
                Environment.Exit(0);
            }
            else
            {
                Run();
            }

        }
    }
}
