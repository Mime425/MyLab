namespace firstlab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            car1.year = 2026;
            Car.setbrand = "audi";
            Console.WriteLine(car1.year);
            int x = Console.ReadLine(car1.getBrand());


        }
    }
}
 

//
/*
public class Car
{
public int year;
public string Model;
public string brand,
public Car() { }
}
*/