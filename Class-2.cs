using System;


namespace Task2;

public class Circle
{
    public double radius{get;set;}
    public double pi = 3.14159;

    public Circle(double radius)
    {
        this.radius=radius;
    }
    public Circle()
    {
        radius=0;
    }
    public void SetRadius(double radius)
    {
        this.radius=radius;
    }
    public double GetRadius()
    {
        return radius;
    }
    public double GetArea()
    {
        return pi * radius * radius;
    }
    public double GetDiameter()
    {
        return radius * 2;
    }
    public double GetCircumference()
    {
        return 2 * pi * radius;
    }
}