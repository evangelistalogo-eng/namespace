using alunosSenai;
using professorSenai;
using escolasenai;


namespace senai
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Alunos a = new Alunos();
            a.idade = 20;
            a.nome = "Fefe";
            

            professor p = new professor();
            p.nome = "Eduardo";
            p.idade = 32;
            p.materia = "Inglês";
            p.cidade = "SJBV";
            p.numero = 592;
            p.alunos = a;
            p.ExibirProfessor();

            
            

        }
    }
}
