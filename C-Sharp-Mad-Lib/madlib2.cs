using System;
using System.Collections.Generic;

namespace SandboxProject
{
    class MadLib2
    {
            public static void Main()
        {
            // Dictionary that maps a key (like "1", "2") to the type of word we want (like "food", "noun")
            // We'll replace each value with the user's actual input as we go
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

            // Loop through each prompt, ask the user for a word of that type, and save their answer
            foreach (KeyValuePair<string, string> prompt in prompts)
            {
                // prompt.Value is the word type (e.g. "food"), prompt.Key is the dictionary key (e.g. "1")
                Console.WriteLine($"Please enter a {prompt.Value}.");
                // Store the user's typed input back into the dictionary under the same key
                prompts[prompt.Key] = Console.ReadLine();
            }

            Console.WriteLine("Here is your Mad Lib Recipe:");
            // Now prompts["1"], prompts["2"], etc. hold the user's actual words instead of the category names
                        Console.WriteLine($"Breakfast {prompts["1"]}:");
                        Console.WriteLine($"You will need: \n 1 {prompts["2"]} tortilla. \n 2 eggs. \n 1/2 {prompts["3"]}.");
                        Console.WriteLine($"1/4 {prompts["4"]} shredded cheese. \n 1 tsp {prompts["5"]} or {prompts["6"]}.");

            Console.WriteLine("");
                        Console.WriteLine($"Instructions: \n 1. Whisk the eggs in a {prompts["7"]} and season with a little {prompts["8"]} and {prompts["9"]}.");
                        Console.WriteLine($"2. Heat the {prompts["5"]} or {prompts["6"]} in a {prompts["10"]} and cook the eggs, {prompts["11"]} constantly, until they reach a {prompts["12"]} consistency.");
                        Console.WriteLine($"3. Mash the {prompts["3"]} with a {prompts["13"]}. \n 4. Warm the tortilla in a {prompts["14"]} or briefly in a {prompts["15"]} to make it {prompts["16"]} and pliable.");
                        Console.WriteLine($"5. Spread the scrambled eggs, {prompts["3"]} and cheese onto the tortilla, roll it up, and {prompts["17"]}.");
            Console.ReadLine();
            Console.WriteLine("Do you want to continue with another Mad Lib, or exit? c/E");
            string continueML = Console.ReadLine();
            if (continueML.ToLower() == "c")
            {
                Program.Main();
            }
            else if (continueML.ToUpper() == "E")
            {
                return;
            }
            else
            {
                return;
            }
        }
    }
}
