/*using System;

interface IAnimal
{
    void MakeSound();
    void Sleep();
}

class Cat : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Meow! Meow!");
    }

    public void Sleep()
    {
        Console.WriteLine("Sleeping...");
    }
}

class Program
{
    static void Main()
    {
        Cat myCat = new Cat();
        myCat.MakeSound();
        myCat.Sleep();
    }
}
*/

//for multiple inheritance 
using System;

// Interface for Driving behavior
interface IDriveable
{
    void Drive();
}

// Interface for Honking behavior
interface IHonkable
{
    void Honk();
}

// Car class implementing IDriveable and IHonkable
class Car : IDriveable, IHonkable
{
    public void Drive()
    {
        Console.WriteLine("Car is driving.");
    }

    public void Honk()
    {
        Console.WriteLine("Car is honking.");
    }
}

class Program
{
    static void Main()
    {
        Car myCar = new Car();
        myCar.Drive();
        myCar.Honk();
    }
}