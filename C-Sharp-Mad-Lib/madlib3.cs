using System;

public class MadLib3
{
	public static void Main()
	{
        // Dictionary that maps a key (like "1", "2") to the type of word we want (like "food", "noun")
        // We'll replace each value with the user's actual input as we go
        var prompts = new Dictionary<string, string>
            {
                
            };

        // Loop through each prompt, ask the user for a word of that type, and save their answer
        foreach (KeyValuePair<string, string> prompt in prompts)
        {
            // prompt.Value is the word type (e.g. "food"), prompt.Key is the dictionary key (e.g. "1")
            Console.WriteLine($"Please enter a {prompt.Value}.");
            // Store the user's typed input back into the dictionary under the same key
            prompts[prompt.Key] = Console.ReadLine();
        }
    }
}
