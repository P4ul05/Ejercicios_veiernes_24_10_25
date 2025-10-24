using System;

class CuentaBancaria
{
    public string Titular { get; set; }
    private double saldo;

    public CuentaBancaria(string titular, double saldoInicial)
    {
        Titular = titular;
        saldo = saldoInicial;
    }

    public void Depositar(double cantidad)
    {
        if (cantidad > 0)
            saldo += cantidad;
    }

    public void Retirar(double cantidad)
    {
        if (cantidad <= saldo)
            saldo -= cantidad;
        else
            Console.WriteLine("Fondos insuficientes.");
    }

    public void MostrarSaldo()
    {
        Console.WriteLine($"Titular: {Titular}, Saldo: {saldo}");
    }
}

class Programa7
{
    static void Main()
    {
        CuentaBancaria c = new CuentaBancaria("Carlos", 1000);
        c.Depositar(500);
        c.Retirar(200);
        c.MostrarSaldo();
    }
}
