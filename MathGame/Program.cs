using MathGame;

var menu = new Menu();

var name = Console.ReadLine();


menu.ShowMenu(name);



(int,int) createEquation()
{
    var random = new Random();
    int number1 = random.Next(1,9);
    int number2 = random.Next(1,9);

    return (number1, number2);
}

string checkResult(int input, (int, int)eq)
{
    if ( input == eq.Item1 + eq.Item2)
    {
        return "Succes";
    } 
    return "Failure";
}



void runGame()
{
    (int, int) eq = createEquation();
    Console.WriteLine($"What is {eq.Item1} + {eq.Item2}");
    string input = Console.ReadLine();
    Console.WriteLine(checkResult(int.Parse(input), eq));

}

runGame();