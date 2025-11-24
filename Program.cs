// See https://aka.ms/new-console-template for more information
int userAnswer;
bool validInput;

Console.WriteLine("Hello!");
do
{
    Console.WriteLine("Number Please...");
    string number = Console.ReadLine();
    validInput = int.TryParse(number, out userAnswer);
    if (!validInput)
    {
        Console.WriteLine("Please enter a valid Number.");
    }
}while (!validInput);

if (userAnswer % 3 == 0 && userAnswer % 5 == 0)
{
    Console.WriteLine("FizzBuzz!");
}
else if (userAnswer % 3 == 0)
{
    Console.WriteLine("Fizz!");
}
else if (userAnswer % 5 == 0)
{
    Console.WriteLine("Buzz!");
}

Console.WriteLine("Thanks For Playing!");

for (int i = 0; i < 100; i++)
{
    if (i % 5 == 0 && i % 3 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (i % 5 == 0)
    {
        Console.WriteLine("Fizz");
    }
    else if (i % 3 == 0)
    {
        Console.WriteLine("Buzz");
    }
    else if (!(i % 5 == 0 && i % 3 ==0))
    {
        Console.WriteLine($"{i}");
    }
}
Console.WriteLine("Well that was Fun!!");