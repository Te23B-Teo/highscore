List<string> highscore = new List<string>();

int antal;
while (true)
{
    Console.WriteLine("Hur många vill du lägga till?");
    string input = Console.ReadLine();
    if (int.TryParse(input, out antal))
    {
        break;
    }
    Console.WriteLine("Det är inte ett antal, försök igen.");
    Thread.Sleep(1500);
    Console.Clear();
}

Console.Clear();
for (int i = 0; i < antal; i++)
{
    Console.WriteLine("Skriv namn:");
    string namn = Console.ReadLine();
    Console.Clear();

    Console.WriteLine("Skriv poäng:");
    string poäng = Console.ReadLine();
    Console.Clear();

    highscore.Add($"{namn}: {poäng}");
}


Console.Clear();
Console.WriteLine("Highscores:");
int listnumber = 1;
foreach (string score in highscore)
{
    Console.WriteLine($"{listnumber}) {score}");
    listnumber++;
}
Console.ReadLine();