using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Test each class on its own first.
        Square testSquare = new Square("Red", 3);
        Console.WriteLine($"Square test: {testSquare.GetColor()}, area {testSquare.GetArea()}");

        Rectangle testRectangle = new Rectangle("Blue", 4, 5);
        Console.WriteLine($"Rectangle test: {testRectangle.GetColor()}, area {testRectangle.GetArea()}");

        Circle testCircle = new Circle("Green", 2);
        Console.WriteLine($"Circle test: {testCircle.GetColor()}, area {testCircle.GetArea():0.00}");
        Console.WriteLine();

        // Put different shapes in one list and treat them all as Shapes.
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Square("Yellow", 4));
        shapes.Add(new Rectangle("Purple", 2, 6));
        shapes.Add(new Circle("Orange", 3));

        foreach (Shape shape in shapes)
        {
            // GetArea() runs the version that belongs to each shape's real type.
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"The {color} shape has an area of {area:0.00}.");
        }
    }
}
