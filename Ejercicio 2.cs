using System;

class Circulo
{
    public double radio;

    public double CalcularArea()
    {
        return Math.PI * Math.Pow(radio, 2);
    }

    public double CalcularPerimetro()
    {
        return 2 * Math.PI * radio;
    }
}

class Programa2
{
    static void Main()
    {
        Circulo c = new Circulo();
        c.radio = 5;
        Console.WriteLine($"Área: {c.CalcularArea():F2}");
        Console.WriteLine($"Perímetro: {c.CalcularPerimetro():F2}");
    }
}
