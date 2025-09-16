
Console.WriteLine("Skriv en text med både siffror och bokstäver:");
string input  = Console.ReadLine();


List<long> talLista = new List<long>();

for (int start = 0; start < input.Length; start++)
{
    if (char.IsDigit(input[start]))
    {
        for (int end = start + 1; end < input.Length; end++)
        {
            if (char.IsDigit(input[end]) && input[start] == input[end])
            {
                string delText = input.Substring(start, end - start + 1);

                bool ärbaraSiffror = true;
                foreach (char c in delText)
                {
                    if (!char.IsDigit(c))
                    {
                        ärbaraSiffror = false;
                        break;
                    }
                }

                bool ingenExtraSiffra = true;
                for (int i = 1; i < delText.Length - 1; i++)
                {
                    if (delText[i] == delText[0])
                    {
                        ingenExtraSiffra = false;
                        break;
                    }
                }

                if (ärbaraSiffror && ingenExtraSiffra && delText.Length > 1)
                {
                    if (long.TryParse(delText, out long tal))
                    {
                        talLista.Add(tal);
                    }
                    else
                     {
                              
                     }

                     Console.Write(input.Substring(0, start));
                     Console.ForegroundColor= ConsoleColor.Cyan;
                     Console.Write(input.Substring(start, end - start + 1));
                     Console.ResetColor();
                     if (end + 1 < input.Length) Console.Write(input.Substring(end + 1));
                     Console.WriteLine();       
                }
            }
        }
    }
}

    long summa = 0;
    foreach (long t in talLista) summa += t;

    Console.WriteLine();
    Console.WriteLine($"Totala summan är: {summa}");