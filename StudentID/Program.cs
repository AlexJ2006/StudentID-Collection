// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System.Runtime.InteropServices;
static void inserBreak()
{
    Console.WriteLine("");
}

HashSet<int> idSet = new HashSet<int>();

while (true)
{
    inserBreak();
    Console.WriteLine("Please enter an ID");
    string input = Console.ReadLine()!;

    if (input == "q")
        break;
    int num = Convert.ToInt32(input);

    if (idSet.Contains(num))
    {
        Console.WriteLine("ID ALREADY TAKEN");
    }
    else
    {
        idSet.Add(num);
    }
}

foreach (int id in idSet)
{
    Console.WriteLine(id);
}
