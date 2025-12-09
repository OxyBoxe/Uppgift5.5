using System;

class Program
{
    static void Main()
    {
        string[] svar = {
            "Ja",
            "Nej",
            "Kanske",
            "Fråga igen",
            "Absolut",
            "Inte en chans",
            "Det ser bra ut",
            "Det ser dåligt ut",
            "Osäkert",
            "Självklart"
        };

        Random rnd = new Random();

        while (true)
        {
            Console.WriteLine("Ställ en fråga (eller skriv 'a' för att avsluta):");
            string fråga = Console.ReadLine();

            if (fråga.ToLower() == "a")
                break;

            int index = rnd.Next(svar.Length);
            Console.WriteLine(svar[index]);
        }
    }
}
