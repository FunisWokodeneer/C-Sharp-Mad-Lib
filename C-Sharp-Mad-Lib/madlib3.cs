using System;
using System.Collections.Generic;
using System.Threading;

namespace SandboxProject
{
    public class MadLib3
    {
        public static void Main()
        {
            var prompts = new Dictionary<string, string>
            {
                {"1", "noun"},
                {"2", "body part"},
                {"3", "plural noun"},
                {"4", "adjective"},
                {"5", "plural noun"},
                {"6", "body part"},
                {"7", "place"},
                {"8", "place"},
                {"9", "verb ending in -ing"},
                {"10", "adjective"},
                {"11", "plural noun"},
                {"12", "verb ending in -ing"},
                {"13", "adjective"},
                {"14", "noun"},
                {"15", "plural noun"},
                {"16", "adjective"},
                {"17", "adjective"},
            };

            foreach (KeyValuePair<string, string> prompt in prompts)
            {
                Console.WriteLine($"Please enter a {prompt.Value}.");
                prompts[prompt.Key] = Console.ReadLine();
            }

            Console.WriteLine("Welcome to Mad Lib #3. Here's your story:");
            Console.WriteLine("");
            Console.WriteLine($"No matter where you are these days, you're bound to run into someone with a cellular {prompts["1"]} attached to his/her {prompts["2"]}. Even young {prompts["3"]} have {prompts["4"]} phones."+
                $" Unfortunately, they seem to bring out the worst {prompts["5"]} in people. Most cell-phone users talk with raised {prompts["6"]} in restaurants, museums, {prompts["7"]}, and even in women's and men's {prompts["8"]}."+
                $" Cell-phone users think nothing of talking at the same time they are {prompts["9"]} their cars. This can be {prompts["10"]} dangerous, especially when they take their {prompts["11"]} off the rode as they {prompts["12"]}."+
                $" Pedestrian phoners are also a/an {prompts["13"]} hazard. Preoccupied with their conversations, they can easily ignore a red {prompts["14"]} and step in front of oncoming {prompts["15"]}, causing all kinds of {prompts["16"]} accidents and {prompts["17"]} pileups.");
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
