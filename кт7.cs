using System;
interface IDrivable
{
    void Drive();
}
abstract class Vehicle
{
    protected string brand;
    protected string model;
    protected int year;
    public Vehicle(string brand, string model, int year)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
    }
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }
    public string Model
    {
        get { return model; }
        set { model = value; }
    }
    public int Year
    {
        get { return year; }
        set { year = value; }
    }
    public abstract void StartEngine();
    public virtual string GetInfo()
    {
        return "Марка: " + brand + ", Модель: " + model + ", Год: " + year;
    }
}
class Car : Vehicle, IDrivable
{
    protected int numberOfDoors;
    public Car(string brand, string model, int year, int numberOfDoors) : base(brand, model, year)
    {
        this.numberOfDoors = numberOfDoors;
    }
    public int NumberOfDoors
    {
        get { return numberOfDoors; }
        set { numberOfDoors = value; }
    }
    public override void StartEngine()
    {
        Console.WriteLine("Двигатель автомобиля брум брум");
    }
    public override string GetInfo()
    {
        return base.GetInfo() + ", дверей: " + numberOfDoors;
    }
    public void Drive()
    {
        Console.WriteLine("Автомобиль " + brand + " " + model + " едет");
    }
}
class Motorcycle : Vehicle, IDrivable
{
    protected bool hasSidecar;
    public Motorcycle(string brand, string model, int year, bool hasSidecar) : base(brand, model, year)
    {
        this.hasSidecar = hasSidecar;
    }
    public bool HasSidecar
    {
        get { return hasSidecar; }
        set { hasSidecar = value; }
    }
    public override void StartEngine()
    {
        Console.WriteLine("Двигатель мотоцикла работает");
    }
    public override string GetInfo()
    {
        return base.GetInfo() + ",уоляска: " + (hasSidecar ? "есть" : "нет");
    }
    public void Drive()
    {
        Console.WriteLine("мотик " + brand + " " + model + " едет");
    }
}
class Program
{
    static void Main()
    {
        Vehicle[] vehicles = new Vehicle[] {
            new Car("chery", "sanya", 2030, 16),
            new Car("tesla", "cyber", 2026, 1),
            new Motorcycle("suuzuuki", "mosh", 2020, false),
            new Motorcycle("ural", "1945", 1944, true)
        };
        foreach (Vehicle v in vehicles)
        {
            Console.WriteLine(v.GetInfo());
            v.StartEngine();
            if (v is IDrivable d) d.Drive();
            Console.WriteLine();
        }
    }
}