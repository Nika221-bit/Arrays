
string[] Sports = {"baseball","Football","Rugbt","MMA"};

foreach (string sport in Sports)

    Console.WriteLine(sport);


for (int i = 0;i < Sports.Length;i++)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(Sports[i]);
}

