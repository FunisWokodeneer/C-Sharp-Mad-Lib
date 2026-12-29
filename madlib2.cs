using System;
using System.Collections.Generic;

namespace SandboxProject
{
    class MadLib2Program
    {
        static void Main()
        {
            var prompts = new Dictionary<string, string>
            {
                { "1", "name" },
                { "2", "adjective" },
                { "3", "plural noun" },
                { "4", "noun" },
                { "5", "verb" },
                { "6", "adverb" },
                { "7", "verb" },
                { "8", "verb" },
                { "9", "name"},
                { "10", "adjective" },
                { "11", "plural noun" },
                { "12", "noun" },
                { "13", "adjective" },
                { "14", "noun" },
                { "15", "adjective" },
                { "16", "adjective" },
                { "17", "noun" },
                { "18", "noun" },
                { "19", "adjective" }
            };

            foreach (KeyValuePair<string, string> prompt in prompts)
            {
                Console.WriteLine($"Please enter a {prompt.Key}.");
                Console.ReadLine();
            }
            Console.WriteLine($"Mad Lib 2: \n \"Welcome to {prompts["1"]}'s Restaurant! What would you like today? We have {prompts["2"]} {prompts["3"]} and {prompts["4"]} for sale. Would you like to {prompts["5"]} {prompts["6"]} or just {prompts["7"]} and be on your way?\" the waiter asks.");
            Console.WriteLine($"\"We would like to {prompts["8"]} in today.\" {prompts["9"]} says. I would like to have {prompts["10"]} {prompts["11"]} and {prompts["12"]}. He would like {prompts["13"]} {prompts["14"]} and {prompts["15"]} also.");
        }
    }
}
