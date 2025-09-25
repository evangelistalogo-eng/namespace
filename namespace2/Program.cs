using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using carroSenai;
using motoSenai;

namespace senaicarro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro c = new Carro();
            Moto m = new Moto();

            c.ano = 2020;
            c.marca = "Gol";
            c.preco = 15999.99;
            c.qtdPneu = 4;
            c.potencia = 1222;
            m.qtdPneu = 2;
            m.potencia = 877;
            m.preco = 12000.00;
            m.marca = "Kawasaki";
            m.ano = 2021;
            m.carro = c;
            c.ExibirCarro();
            m.ExibirMoto();

        }
    }
}


