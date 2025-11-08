using CalculatorApp;


var add = new Calculator(10, 5, '+');
var sub = new Calculator(10, 5, '-');
var mul = new Calculator(10, 5, '*');
var div = new Calculator(10, 5, '/');

Console.WriteLine($"10 + 5 = {add.Calculate()}");
Console.WriteLine($"10 - 5 = {sub.Calculate()}");
Console.WriteLine($"10 * 5 = {mul.Calculate()}");
Console.WriteLine($"10 / 5 = {div.Calculate()}");