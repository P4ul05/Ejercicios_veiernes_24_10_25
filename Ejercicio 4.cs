using System;

class Rectangulo
{
    public double Base;
    public double Altura;

    public double CalcularArea() => Base * Altura;
    public double CalcularPerimetro() => 2 * (Base + Altura);

    public void MostrarDatos()
    {
        Console.WriteLine($"Área: {CalcularArea()}");
        Console.WriteLine($"Perímetro: {CalcularPerimetro()}");
    }
}

class Programa5
{
    static void Main()
    {
        Rectangulo r = new Rectangulo();
        r.Base = 5;
        r.Altura = 3;
        r.MostrarDatos();
    }
}
