using System;
using System.Collections.Generic;

public class Reserva
{
    public List<Pessoa> Hospedes { get; set; }
    public Suite Suite { get; set; }
    public int DiasReservados { get; set; }

    public Reserva(int diasReservados)
    {
        DiasReservados = diasReservados;
        Hospedes = new List<Pessoa>();
    }

    public void CadastrarSuite(Suite suite)
    {
        Suite = suite;
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
        if (Suite.Capacidade >= hospedes.Count)
        {
            Hospedes = hospedes;
        }
        else
        {
            throw new Exception("Quantidade de hóspedes maior que a capacidade da suíte.");
        }
    }

    public int ObterQuantidadeHospedes()
    {
        return Hospedes.Count;
    }

    public decimal CalcularValorDiaria()
    {
        decimal valor = DiasReservados * Suite.ValorDiaria;

        if (DiasReservados > 10)
        {
            valor *= 0.9m; // desconto de 10%
        }

        return valor;
    }
}
