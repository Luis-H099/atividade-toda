using System;
using System.Collections.Generic;

class Program
{
    static List<Aluno> alunos = new List<Aluno>();

    static void Main()
    {
        int opcao = 0;

        while (opcao != 6)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE IMPRESSÕES SENAC ===");
            Console.WriteLine("1. Cadastrar novo aluno");
            Console.WriteLine("2. Comprar impressões");
            Console.WriteLine("3. Realizar impressões");
            Console.WriteLine("4. Consultar saldo de todos os alunos");
            Console.WriteLine("5. Consultar histórico de todos os alunos");
            Console.WriteLine("6. Sair");

            Console.Write("Escolha uma opção: ");
            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Entrada inválida. Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                continue;
            }

            Console.Clear();

            switch (opcao)
            {
                case 1:
                    CadastrarAluno();
                    break;
                case 2:
                    ComprarImpressoes();
                    break;
                case 3:
                    RealizarImpressoes();
                    break;
                case 4:
                    ConsultarSaldos();
                    break;
                case 5:
                    ConsultarHistorico();
                    break;
                case 6:
                    Console.WriteLine("Encerrando o sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (opcao != 6)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    static void CadastrarAluno()
    {
        Console.Write("Nome do aluno: ");
        string nome = Console.ReadLine();

        int novoCodigo = alunos.Count + 1; // simula auto incremento
        Aluno novoAluno = new Aluno
        {
            codigo = novoCodigo,
            nome = nome,
            saldo_impressoes = 0
        };

        alunos.Add(novoAluno);
        Console.WriteLine("Aluno cadastrado com sucesso! Código: " + novoAluno.codigo);
    }

    static Aluno BuscarAluno()
    {
        Console.Write("Digite o código do aluno: ");
        int codigo = int.Parse(Console.ReadLine());

        foreach (var aluno in alunos)
        {
            if (aluno.codigo == codigo)
            {
                return aluno;
            }
        }

        Console.WriteLine("Aluno não encontrado.");
        return null;
    }

    static void ComprarImpressoes()
    {
        Aluno aluno = BuscarAluno();
        if (aluno != null)
        {
            Console.Write("Quantidade de impressões para comprar: ");
            int quantidade = int.Parse(Console.ReadLine());

            if (quantidade <= 0)
            {
                Console.WriteLine("Quantidade inválida.");
            }
            else
            {
                aluno.saldo_impressoes += quantidade;
                aluno.historico.Add($"Comprou {quantidade} impressões.");
                Console.WriteLine("Compra realizada com sucesso!");
            }
        }
    }

    static void RealizarImpressoes()
    {
        Aluno aluno = BuscarAluno();
        if (aluno != null)
        {
            Console.Write("Quantidade de impressões a realizar: ");
            int quantidade = int.Parse(Console.ReadLine());

            if (quantidade <= 0)
            {
                Console.WriteLine("Quantidade inválida.");
            }
            else if (quantidade > aluno.saldo_impressoes)
            {
                Console.WriteLine("Saldo insuficiente para realizar as impressões.");
            }
            else
            {
                aluno.saldo_impressoes -= quantidade;
                aluno.historico.Add($"Realizou {quantidade} impressões.");
                Console.WriteLine("Impressões realizadas com sucesso!");
            }
        }
    }

    static void ConsultarSaldos()
    {
        foreach (var aluno in alunos)
        {
            Console.WriteLine($"Código: {aluno.codigo}, Nome: {aluno.nome}, Saldo: {aluno.saldo_impressoes} impressões");
        }
    }

    static void ConsultarHistorico()
    {
        foreach (var aluno in alunos)
        {
            Console.WriteLine($"\nHistórico de {aluno.nome} (Código: {aluno.codigo}):");
            if (aluno.historico.Count == 0)
            {
                Console.WriteLine("  Nenhuma atividade registrada.");
            }
            else
            {
                foreach (var registro in aluno.historico)
                {
                    Console.WriteLine($"  - {registro}");
                }
            }
        }
    }
}