using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using veiculoSenai;
using carroSenai;

namespace motoSenai
{
    public class Moto: Veiculo
    {
        public int ano;
        public string marca;
        public double preco;
        public Carro carro;
        public void ExibirMoto()
        {
            Console.WriteLine($"Ano - {ano} Marca - {marca} Preço - {preco}");
            ExibirVeiculo();
            carro.ExibirCarro();
        }
    }
}
