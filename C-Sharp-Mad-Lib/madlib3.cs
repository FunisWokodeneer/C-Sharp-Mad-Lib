using System;
using System.Collections.Generic;

namespace SandboxProject
{
    public class MadLib3
    {
        public static void Main()
        {
            var prompts = new Dictionary<string, string>
            {
                { "1", "cellular device" },
                { "2", "body part" }
            };

            foreach (KeyValuePair<string, string> prompt in prompts)
            {
                Console.WriteLine($"Please enter a {prompt.Value}.");
                prompts[prompt.Key] = Console.ReadLine();
            }

            Console.WriteLine("Welcome to Mad Lib #3. Here's your story:");
            Console.WriteLine("");
            Console.WriteLine($"No matter where you are these days, you're bound to run into someone with a cellular {prompts["1"]} attached to his/her {prompts["2"]}.");
        }
    }
}
