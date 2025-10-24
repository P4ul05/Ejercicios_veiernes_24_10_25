using System;

class Producto
{
    private string nombre;
    private double precio;

    public string Nombre
    {
        get => nombre;
        set => nombre = value;
    }

    public double Precio
    {
        get => precio;
        set
        {
            if (value >= 0)
                precio = value;
            else
                Console.WriteLine("El precio no puede ser negativo.");
        }
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Producto: {Nombre}, Precio: {Precio}");
    }
}

class Programa9
{
    static void Main()
    {
        Producto p = new Producto();
        p.Nombre = "Laptop";
        p.Precio = 800;
        p.MostrarInfo();
    }
}
