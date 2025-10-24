using System;

class Animal
{
    public virtual void HacerSonido()
    {
        Console.WriteLine("Sonido de animal...");
    }
}

class Perro : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Guau");
    }
}

class Gato : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Miau");
    }
}

class Programa10
{
    static void Main()
    {
        Animal a1 = new Perro();
        Animal a2 = new Gato();

        a1.HacerSonido(); // Guau
        a2.HacerSonido(); // Miau
    }
}
