using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Pessoa> hospedes = new List<Pessoa>
        {
            new Pessoa("Guilherme", "Pedreira"),
            new Pessoa("Gabriel", "Silva")
        };

        Suite suite = new Suite("Premium", 2, 150);

        Reserva reserva = new Reserva(12);
        reserva.CadastrarSuite(suite);
        reserva.CadastrarHospedes(hospedes);

        Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
        Console.WriteLine($"Valor da diária: R$ {reserva.CalcularValorDiaria()}");
    }
}
