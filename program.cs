using System;
using System.Collections.Generic;

class Veiculo
{
    public virtual void Acelerar()
    {
        Console.WriteLine("Veículo acelerando...");
    }
}

class Carro : Veiculo
{
    public override void Acelerar()
    {
        Console.WriteLine("Carro acelerando rapidamente...");
    }
}

class Caminhao : Veiculo
{
    public override void Acelerar()
    {
        Console.WriteLine("Caminhão ganhando velocidade lentamente...");
    }
}

class Moto : Veiculo
{
    public override void Acelerar()
    {
        Console.WriteLine("Moto acelerando com agilidade!");
    }
}

class Program
{
    static void Main()
    {
        List<Veiculo> veiculos = new List<Veiculo>()
        {
            new Carro(),
            new Caminhao(),
            new Moto()
        };

        foreach (Veiculo v in veiculos)
        {
            v.Acelerar(); // polimorfismo em ação
        }
    }
}
