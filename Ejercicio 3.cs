using System;

class Estudiante
{
    public string nombre;
    public double nota1, nota2, nota3;

    public double CalcularPromedio()
    {
        return (nota1 + nota2 + nota3) / 3;
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Promedio: {CalcularPromedio():F2}");
    }
}

class Programa3
{
    static void Main()
    {
        Estudiante e = new Estudiante();
        e.nombre = "Ana";
        e.nota1 = 8.5;
        e.nota2 = 9.0;
        e.nota3 = 7.5;
        e.MostrarDatos();
    }
}
