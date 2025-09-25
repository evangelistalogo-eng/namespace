using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using veiculoSenai;

namespace carroSenai
{
    public class Carro: Veiculo
    {
        public int ano;
        public string marca;
        public double preco;

        public void ExibirCarro()
        {
            Console.WriteLine($"Ano - {ano} Marca - {marca} Preço - {preco}");
            ExibirVeiculo();
        }
    }

}

