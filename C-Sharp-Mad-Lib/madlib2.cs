using System;
using System.Collections.Generic;

namespace SandboxProject
{
    class MadLib2
    {
            public static void Main()
        {
            var prompts = new Dictionary<string, string>
            {
                { "1", "food" },
                { "2" , "food" },
                { "3", "food" },
                { "4", "measuring unit" },
                { "5", "food" },
                { "6", "food" },
                { "7", "noun" },
                { "8", "seasoning" },
                { "9", "seasoning" },
                { "10", "noun" },
                { "11", "verb ending in -ing" },
                { "12", "adjective" },
                { "13", "noun" },
                { "14", "noun" },
                { "15", "noun" },
                { "16", "adjective" },
                { "17", "verb" }
            };

            foreach (KeyValuePair<string, string> prompt in prompts)
            {
                Console.WriteLine($"Please enter a {prompt.Key}.");
                Console.ReadLine();
            }

            Console.WriteLine("Here is your Mad Lib Recipe:");
                        Console.WriteLine($"Breakfast {prompts["1"]}:");
                        Console.WriteLine($"You will need: \n 1 {prompts["2"]} tortilla. \n 2 eggs. \n 1/2 {prompts["3"]}.");
                        Console.WriteLine($"1/4 {prompts["4"]} shredded cheese. \n 1 tsp {prompts["5"]} or {prompts["6"]}.");

            Console.WriteLine("");
                        Console.WriteLine($"Instructions: \n 1. Whisk the eggs in a {prompts["7"]} and season with a little {prompts["8"]} and {prompts["9"]}.");
                        Console.WriteLine($"2. Heat the {prompts["5"]} or {prompts["6"]} in a {prompts["10"]} and cook the eggs, {prompts["11"]} constantly, until they reach a {prompts["12"]} consistency.");
                        Console.WriteLine($"3. Mash the {prompts["3"]} with a {prompts["13"]}. \n 4. Warm the tortilla in a {prompts["14"]} or briefly in a {prompts["15"]} to make it {prompts["16"]} and pliable.");
                        Console.WriteLine($"5. Spread the scrambled eggs, {prompts["3"]} and cheese onto the tortilla, roll it up, and {prompts["17"]}.");
        }
    }
}
