using CalculatorApp;

var first = new Calculator(9, 3, '/');
Console.WriteLine($"9 / 3 = {first.Calculate()}");

var add = new Calculator(4, 6, '+');
Console.WriteLine($"4 + 6 = {add.Calculate()}");

var sub = new Calculator(4, 6, '-');
Console.WriteLine($"4 - 6 = {sub.Calculate()}");

var mul = new Calculator(4, 6, '*');
Console.WriteLine($"4 * 6 = {mul.Calculate()}");