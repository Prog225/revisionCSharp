// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("Bienvenue dans la calculatrice C#");
double num1;
while (true)
{
    Console.WriteLine("Entrez le premier nombre :");
    string input = Console.ReadLine();
    if (double.TryParse(input, out num1))
        break;
    Console.WriteLine("Entrée invalide — veuillez saisir un nombre.");
}

double num2;
while (true)
{
    Console.WriteLine("Entrez le deuxième nombre :");
    string input = Console.ReadLine();
    if (double.TryParse(input, out num2))
        break;
    Console.WriteLine("Entrée invalide — veuillez saisir un nombre.");
}
Console.WriteLine("Choisissez une opération (+, -, *, /) :");
string operation = Console.ReadLine();
double result = 0;
switch (operation)
{
    case "+":
        result = num1 + num2;
        break;
    case "-":
        result = num1 - num2;
        break;
    case "*":
        result = num1 * num2;
        break;
    case "/":
        if (num2 != 0)
        {
            result = num1 / num2;
        }
        else
        {
            Console.WriteLine("Erreur : Division par zéro !");
            return;
        }
        break;
    default:
        Console.WriteLine("Opération invalide !");
        return;
}
Console.WriteLine($"Résultat : {result}");  
