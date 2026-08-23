Console.WriteLine("Hello!");
Console.WriteLine("Input your first number:");
int firstNumber;
string firstInput = Console.ReadLine();

while (!int.TryParse(firstInput, out firstNumber))
{
    Console.WriteLine("This is not a number. Try again:");
    firstInput = Console.ReadLine();
}

Console.WriteLine("Input your second number:");
int secondNumber;
string secondInput = Console.ReadLine();

while (!int.TryParse(secondInput, out secondNumber))
{
    Console.WriteLine("This is not a number. Try again:");
    secondInput = Console.ReadLine();
}


    Console.WriteLine("What do you want to do?");
    Console.WriteLine("[A]dd numbers");
    Console.WriteLine("[S]ubtract numbers");
    Console.WriteLine("[M]ultiply numbers");
    Console.WriteLine("[D]ivide numbers");

    char choice = Console.ReadKey(true).KeyChar;
    choice = char.ToLower(choice);

    if (choice == 'a')
    {
        int result = firstNumber + secondNumber;
        Console.WriteLine($"\n{firstNumber} + {secondNumber} = {result}");
    }
    else if (choice == 's')
    {
        int result = firstNumber - secondNumber;
        Console.WriteLine($"\n{firstNumber} - {secondNumber} = {result}");
    }
    else if (choice == 'm')
    {
        int result = firstNumber * secondNumber;
        Console.WriteLine($"\n{firstNumber} * {secondNumber} = {result}");
    }
    else if (choice == 'd')
    {
        if (secondNumber == 0)
        {
            Console.WriteLine("\nCannot divide by zero.");
        }
        else
        {
            double result = (double)firstNumber / secondNumber;
            Console.WriteLine($"\n{firstNumber} / {secondNumber} = {result}");
        }
    }
    else
    {
        Console.WriteLine("\nUnknown option.");
    }


Console.ReadKey();
