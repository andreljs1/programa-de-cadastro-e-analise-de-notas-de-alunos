using System;

namespace programa_de_cadastro_e_análise_de_notas_de_alunos
{
    internal class Program
    {
        static void Main()
        {
            const int maxStudents = 5;
            string[] nomes = new string[maxStudents];
            double[,] notas = new double[maxStudents, 2];
            int totalAlunos = 0;
            Console.Write("Cadastro de Alunos\n");

            while (totalAlunos < maxStudents)
            {
                Console.Write("Digite o nome do aluno (ou \"sair\" para encerrar): ");
                string nome = Console.ReadLine();

                if (nome.ToLower() == "sair") break;

                nomes[totalAlunos] = nome;

                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"Digite a nota {j + 1} do aluno {nome}: ");
                    notas[totalAlunos, j] = double.Parse(Console.ReadLine());
                }

                totalAlunos++;
            }

            Console.Write("\nAlunos\tMedia\tSituação\n");

            for (int i = 0; i < totalAlunos; i++)
            {
                double soma = 0;
                for (int j = 0; j < 2; j++)
                {
                    soma += notas[i, j];
                }
                double media = soma / 2;

                string situacao;

                if (media >= 6)
                {
                    situacao = "Aprovado";
                }
                else
                {
                    situacao = "Reprovado";
                }

                Console.Write($"{nomes[i]}\t{media}\t{situacao}\n");
            }
        }
    }
}
