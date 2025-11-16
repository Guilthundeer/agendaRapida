using System;
using System.Collections.Generic;
using System.Globalization;

namespace SistemaAgenda
{
    class Program
    {
 
        private static Dictionary<DateTime, string> agenda = new Dictionary<DateTime, string>();

        static void Main(string[] args)
        {
            bool continuar = true;

            Console.WriteLine("=== SISTEMA DE AGENDA ===\n");

            while (continuar)
            {
                continuar = Menu();
            }

            Console.WriteLine("\nObrigado por usar o Sistema de Agenda!");
        }


        static bool Menu()
        {
            Console.WriteLine("\n--- MENU PRINCIPAL ---");
            Console.WriteLine("1. Adicionar anotação");
            Console.WriteLine("2. Consultar anotação");
            Console.WriteLine("3. Listar todas as anotações");
            Console.WriteLine("4. Sair");
            Console.Write("\nEscolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarAnotacao();
                    return true;
                case "2":
                    ConsultarAnotacao();
                    return true;
                case "3":
                    ListarTodasAnotacoes();
                    return true;
                case "4":
                    return false;
                default:
                    Console.WriteLine("\nOpção inválida! Tente novamente.");
                    return true;
            }
        }


        static void AdicionarAnotacao()
        {
            Console.WriteLine("\n--- ADICIONAR ANOTAÇÃO ---");

            DateTime data = LerData();

            Console.Write("Digite a anotação: ");
            string anotacao = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(anotacao))
            {
                Console.WriteLine("\nAnotação não pode ser vazia!");
                return;
            }

            if (agenda.ContainsKey(data))
            {
                Console.Write("\nJá existe uma anotação para esta data. Deseja substituir? (S/N): ");
                string resposta = Console.ReadLine().ToUpper();

                if (resposta != "S")
                {
                    Console.WriteLine("\nOperação cancelada.");
                    return;
                }

                agenda[data] = anotacao;
                Console.WriteLine("\nAnotação atualizada com sucesso!");
            }
            else
            {
                agenda.Add(data, anotacao);
                Console.WriteLine("\nAnotação adicionada com sucesso!");
            }
        }


        static void ConsultarAnotacao()
        {
            Console.WriteLine("\n--- CONSULTAR ANOTAÇÃO ---");

            DateTime data = LerData();

            if (agenda.ContainsKey(data))
            {
                Console.WriteLine($"\nData: {data:dd/MM/yyyy}");
                Console.WriteLine($"Anotação: {agenda[data]}");
            }
            else
            {
                Console.WriteLine("\nNenhuma anotação encontrada para esta data.");
            }
        }


        static void ListarTodasAnotacoes()
        {
            Console.WriteLine("\n--- TODAS AS ANOTAÇÕES ---");

            if (agenda.Count == 0)
            {
                Console.WriteLine("\nNenhuma anotação registrada ainda.");
                return;
            }


            var anotacoesOrdenadas = new List<KeyValuePair<DateTime, string>>(agenda);
            anotacoesOrdenadas.Sort((x, y) => x.Key.CompareTo(y.Key));

            Console.WriteLine($"\nTotal de anotações: {agenda.Count}\n");

            foreach (var item in anotacoesOrdenadas)
            {
                Console.WriteLine($"Data: {item.Key:dd/MM/yyyy}");
                Console.WriteLine($"Anotação: {item.Value}");
                Console.WriteLine(new string('-', 50));
            }
        }


        static DateTime LerData()
        {
            DateTime data;
            bool dataValida = false;

            do
            {
                Console.Write("Digite o dia (1-31): ");
                if (!int.TryParse(Console.ReadLine(), out int dia))
                {
                    Console.WriteLine("Dia inválido! Digite um número.");
                    continue;
                }

                Console.Write("Digite o mês (1-12): ");
                if (!int.TryParse(Console.ReadLine(), out int mes))
                {
                    Console.WriteLine("Mês inválido! Digite um número.");
                    continue;
                }

                Console.Write("Digite o ano: ");
                if (!int.TryParse(Console.ReadLine(), out int ano))
                {
                    Console.WriteLine("Ano inválido! Digite um número.");
                    continue;
                }

                // Tenta criar a data
                try
                {
                    data = new DateTime(ano, mes, dia);
                    dataValida = true;
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("\nData inválida! Verifique os valores digitados e tente novamente.\n");
                    data = DateTime.MinValue;
                }

            } while (!dataValida);

            return data;
        }
    }
}