using System;
using TrabalhoEsteban2bimestre;

namespace SuporteTecnico
{
    class Program
    {
        static void Main(string[] args)
        {
            SistemaSuporte sistema = new SistemaSuporte();

            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine("===== SUPORTE TÉCNICO =====");
                Console.WriteLine("1 - Registrar Chamada ");
                Console.WriteLine("2 - Atender Chamada ");
                Console.WriteLine("3 - Exibir Fila ");
                Console.WriteLine("4 - Ordenar por Prioridade ");
                Console.WriteLine("5 - Exibir Histórico ");
                Console.WriteLine("6 - Exibir Matriz ");
                Console.WriteLine("0 - Sair ");

                Console.Write("\nEscolha: ");
                opcao = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        sistema.RegistrarChamada();
                        break;

                    case 2:
                        sistema.AtenderChamada();
                        break;

                    case 3:
                        sistema.ExibirFila();
                        break;

                    case 4:
                        sistema.OrdenarPorPrioridade();
                        break;

                    case 5: 
                        sistema.ListarChamado();
                        break;
                    case 6:
                        sistema.ExibirMatriz();
                        break;

                    case 0:
                        Console.WriteLine("Encerrando...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcao != 0);
        }
    }
}