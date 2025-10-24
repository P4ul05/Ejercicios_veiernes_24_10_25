using System;

class Vehiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
}

class Auto : Vehiculo
{
    public void Acelerar()
    {
        Console.WriteLine($"El auto {Marca} {Modelo} está acelerando.");
    }
}

class Programa8
{
    static void Main()
    {
        Auto a = new Auto { Marca = "Toyota", Modelo = "Corolla" };
        a.Acelerar();
    }
}
