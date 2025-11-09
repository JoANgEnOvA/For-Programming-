using System;
					
public class Program
{
	public static void Main()
	{
		Console.WriteLine("Hello this is my Calculator! ꉂ(˵˃ ᗜ ˂˵)");
		Console.WriteLine("Enter first number: ");
		double num1 = Convert.ToDouble(Console.ReadLine());
		Console.WriteLine("Enter first number: ");
		double num2 = Convert.ToDouble(Console.ReadLine());
		Console.WriteLine("Choose operation (+, -, *, /): ");
		string op = Console.ReadLine();
		double result = 0;
		
		switch (op)
		{
			case "+": result = num1 + num2; break;
			case "-": result = num1 - num2; break;
			case "*": result = num1 * num2; break;
			case "/": result = num1 / num2; break;
			default: Console.WriteLine("Invalid operation! (˶˃⤙˂˶)"); return;
		}
			Console.WriteLine($"Result; {result}");
	}
}