using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using escolasenai;
using alunosSenai;

namespace professorSenai
{
    public class professor: Escola
    {
        public string nome;
        public int idade;
        public string materia;
        public Alunos alunos;

        public void ExibirProfessor()
        {
            Console.WriteLine($"Nome: {nome} - Idade: {idade} - Matéria: {materia}");
            ExibirEscola();
            alunos.ExibirAluno();
        }
    }
}
