// Create a console application to overload “+” and “-“ operator for
// adding the areas of 2 circles and getting their area difference respectively.

using Assignment3._2._3;

Circle circle1 = new Circle();
Circle circle2 = new Circle();

Console.Write("Enter radius of circle 1: ");
circle1.Radius = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter radius of circle 2: ");
circle2.Radius = Convert.ToDouble(Console.ReadLine());

double areaSum = circle1 + circle2;
double areaDiff = circle1 - circle2;

Console.WriteLine($"Sum of areas of circle 1 and circle 2: {areaSum}");
Console.WriteLine($"Difference of areas of circle 1 and circle 2: {areaDiff}");

