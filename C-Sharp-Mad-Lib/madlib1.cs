using System;

namespace SandboxProject
{
  class MadLib1
  {
      public static void Main()
    {
      //Fill in the mad lib!
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("It's Time for Mad Libs!");
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a last name.");
      Console.ResetColor();
      string lastName = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter an adjective.");
      Console.ResetColor();
      string adj1 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a plural noun.");
      Console.ResetColor();
      string plural1 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT plural noun.");
      Console.ResetColor();
      string plural2 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a noun.");
      Console.ResetColor();
      string noun1 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT adjective.");
      Console.ResetColor();
      string adj2 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT noun.");
      Console.ResetColor();
      string noun2 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter an adverb.");
      Console.ResetColor();
      string adv = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT noun.");
      Console.ResetColor();
      string noun3 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT adjective.");
      Console.ResetColor();
      string adj3 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT Plural Noun.");
      Console.ResetColor();
      string plural3 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter someone in the room right now.");
      Console.ResetColor();
      string pir = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT adjective.");
      Console.ResetColor();
      string adj4 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT noun.");
      Console.ResetColor();
      string noun4 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERNET adjective.");
      Console.ResetColor();
      string adj5 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT adjective.");
      Console.ResetColor();
      string adj6 = Console.ReadLine();
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT noun.");
      Console.ResetColor();
      string noun5 = Console.ReadLine(); 
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT noun.");
      Console.ResetColor();
      string noun6 = Console.ReadLine();  
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("Please enter a DIFFERENT adjective.");
      Console.ResetColor();
      string adj7 = Console.ReadLine();
      
      //FINALLY THE MAD LIB!!
      string madLib = $"FILM \n {lastName} Theaters offers a/an {adj1} program of foreign {plural1} never before seen in American {plural2}. The first film to be shown will be Henry and the {noun1}. This is the {adj2} love story of a man and his {noun2}. It will be shown {adv} until the end of the {noun3}. \n STAGE \n Appearing in our {adj3} theater for the next three {plural3} is {pir}, that very {adj4} star of stage, screen, and {noun4}. He/She will be appearing with our {adj5} repertory company in nightly performances of William Shakespeare's {adj6} comedy, A Midsummer Night's {noun5}. Tickets can be purchased now at the {noun6} office by telephone, fax, or {adj7} card.";
      Console.ForegroundColor = ConsoleColor.Cyan;
      Console.WriteLine(madLib);
      Console.ResetColor();
      Console.ReadLine();  // Keep the console window open so you can read the story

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
