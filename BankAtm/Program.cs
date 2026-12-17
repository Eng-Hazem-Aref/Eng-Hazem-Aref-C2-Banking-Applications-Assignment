int truePin = 1234;

for (int i = 3; i > 0; i--)
{
    Console.Write("Enter PIN: ");
    string input = Console.ReadLine();
    int.TryParse(input, out int pin);
    if (pin == truePin)
    {
        break;
    }
    else
    {
        Console.WriteLine($"Wrong PIN. Attempts left: {i-1}");
    }
    
}
