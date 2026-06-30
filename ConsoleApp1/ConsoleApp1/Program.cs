using System;

namespace ConsoleApp1;


// task 1

// public abstract class Device
// {
//     public string Model { get; set; }
//     public string Characteristics { get; set; }
//
//
//     public Device(string model, string characteristics)  //// abstrak class da islemez ama miras alacakq class larda isleyecek
//     {
//         Model = model;
//         Characteristics = characteristics;
//     }
//
//     public virtual void Show()
//     {
//         Console.WriteLine($"Model: {Model}");
//     }
//     
//     public abstract void Sound();
//     public abstract void Desc();
// }
//
// public class Kettle : Device
// {
//     public Kettle(string model, string characteristics) : base(model, characteristics) {}
//     
//     public override void Sound()
//     {
//         Console.WriteLine("Kettle voice: Fııısss");   
//     }
//     
//     public override void Desc()
//     {
//         Console.WriteLine($"Characteristics: {Characteristics}");
//     }
//
//     public override void Show() 
//     {
//         Console.WriteLine($"Çaydan Modeli: {Model}");
//     }
// }
//
// public class Microwave : Device
// {
//     public Microwave(string model, string characteristics) : base(model, characteristics) {}
//
//     public override void Sound()
//     {
//         Console.WriteLine("Microwave Səsi: Bzzz-Bzzz / Dinq!");
//     }
//     
//     public override void Desc()
//     {
//         Console.WriteLine($"Characteristics: {Characteristics}");
//     }
//
//     public override void Show() 
//     {
//         Console.WriteLine($"Microwave voice: {Model}");
//     }
// }
//
// public class Car : Device
// {
//     public Car(string model, string characteristics) : base(model, characteristics) {}
//
//     public override void Sound()
//     {
//         Console.WriteLine("Car Səsi: Vrum Vrum! (OM606)");
//     }
//     
//     public override void Desc()
//     {
//         Console.WriteLine($"Characteristics: {Characteristics}");
//     }
//
//     public override void Show() 
//     {
//         Console.WriteLine($"Car voice: {Model}");
//     }
// }
//
// public class Steamboat : Device
// {
//     public Steamboat(string model, string characteristics) : base(model, characteristics) {}
//
//     public override void Sound()
//     {
//         Console.WriteLine("Steamboat Səsi: Tuuuuoot!");
//     }
//     
//     public override void Desc()
//     {
//         Console.WriteLine($"Characteristics: {Characteristics}");
//     }
//
//     public override void Show() 
//     {
//         Console.WriteLine($"Steamboat voice: {Model}");
//     }
// }
//
// class Program
// {
//     static void Main(string[] args)
//     {
//      
//       
//         
//         Device[] devices = new Device[]
//         {
//             new Kettle("Philips HD9350", "Metal korpus, 1.7L"),
//             new Microwave("Samsung ME83M", "800W, Solo, Gümüşü"),
//             new Car("Mercedes W140", "1997 OM606 Turbo Diesel"),
//             new Steamboat("Steam-Ship 1912", "Buxar mühərrikli")
//         };
//         foreach (Device d in devices)
//         {
//             d.Show();
//             d.Desc();
//             d.Sound();
//             Console.WriteLine("-----------------------------");
//         }
//     }
// }


public abstract class Shape
{
    public abstract double Area();
}
public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;
}


public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }
    
    public override double Area() => Math.PI * Radius * Radius; 
}


public class RightTriangle : Shape
{
    public double SideA { get; set; }
    public double SideB { get; set; }

    public RightTriangle(double sideA, double sideB)
    {
        SideA = sideA;
        SideB = sideB;
    }

    public override double Area() => (SideA * SideB) / 2;
}


public class Trapezium : Shape
{
    public double BaseA { get; set; }
    public double BaseB { get; set; }
    public double Height { get; set; }

    public Trapezium(double baseA, double baseB, double height)
    {
        BaseA = baseA;
        BaseB = baseB;
        Height = height;
    }

    public override double Area() => ((BaseA + BaseB) / 2) * Height;
}


class Program
{
    static void Main(string[] args)
    {
      
        Shape[] shapes = new Shape[]
        {
            new Rectangle(5, 10),
            new Circle(3),
            new RightTriangle(6, 8),
            new Trapezium(4, 6, 5)
        };

        
        foreach (Shape shape in shapes)
        {
            SaheniGoster(shape);
        }
    }
    
    static void SaheniGoster(Shape fiqur)
    {
        Console.WriteLine($"{fiqur.GetType().Name} Fiqurunun Sahəsi: {fiqur.Area():F2}");
    }
}