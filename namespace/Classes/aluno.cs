using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alunosSenai
{
    public class Alunos
    {
        public int idade;
        public string nome;

        public void ExibirAluno()
        {
            Console.WriteLine($" Nome: {nome} - Idade: {idade}");
        }
    }
}
