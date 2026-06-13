using System;
using System.Collections.Generic;
using System.Linq;
using static TrabalhoEsteban2bimestre.ChamadodeTi;

namespace TrabalhoEsteban2bimestre
{
    public class SistemaSuporte
    {
        private Queue<ChamadodeTi.Chamada> filaChamado = new Queue<ChamadodeTi.Chamada>();
        private Stack<ChamadodeTi.Chamada> historicoChamadas = new Stack<ChamadodeTi.Chamada>();
        private List<ChamadodeTi.Chamada> listaChamados = new List<ChamadodeTi.Chamada>();

        private int numeroChamado = 1;
        private string[,] matrizChamados = new string[100, 5];
        private int linhaMatriz = 0;
        
        public void RegistrarChamada()
        {
           
            int numerochamado = this.numeroChamado;
            this.numeroChamado++;
            Console.WriteLine($"Número do chamado: {numerochamado}");

            Console.Write("Nome do Cliente: ");
            string nome = Console.ReadLine();

            string[] tiposProblemas =
           {
                "Rede",
                "Hardware",
                "Software",
                "Sistema",
                "Outros"
            };
            Console.WriteLine("Escolha o tipo de problema:");

            for (int i = 0; i < tiposProblemas.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {tiposProblemas[i]}");
            }

            int opcao;
            Console.Write("Opção: ");
            while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > tiposProblemas.Length)
            {
                Console.Write("Opção inválida. Digite novamente: ");
            }

            string problema = tiposProblemas[opcao - 1];

            if (problema == "Outros")
            {
                Console.Write("Descreva o problema: ");
                problema = Console.ReadLine();
            }

            bool status = false;
            Console.WriteLine(status == false ? "Pendente." : "Resolvido.");

            Console.Write("Prioridade (1: menor grau - 5: maior grau ): ");
            int prioridade;
            while (!int.TryParse(Console.ReadLine(), out prioridade) || prioridade < 1 || prioridade > 5)
            {
                Console.Write("Prioridade inválida. Digite um número entre 1 e 5: ");
            }

            var chamado = new ChamadodeTi.Chamada
            {
                NumeroChamado = numerochamado,
                Nome = nome,
                Problema = problema,
                Status = status,
                Prioridade = prioridade
            };

            filaChamado.Enqueue(chamado);
            listaChamados.Add(chamado);

            matrizChamados[linhaMatriz, 0] = chamado.NumeroChamado.ToString();
            matrizChamados[linhaMatriz, 1] = chamado.Nome;
            matrizChamados[linhaMatriz, 2] = chamado.Problema;
            matrizChamados[linhaMatriz, 3] = chamado.Status ? "Resolvido" : "Pendente";
            matrizChamados[linhaMatriz, 4] = chamado.Prioridade.ToString();

             linhaMatriz++;

            Console.WriteLine("Chamado registrado com sucesso.");
        }

        public void AtenderChamada()
        {
            if (filaChamado.Count == 0)
            {
                Console.WriteLine("Nenhum chamado na fila.");
                return;
            }

            ChamadodeTi.Chamada chamado = filaChamado.Dequeue();

            chamado.Status = true;

            for (int i = 0; i < linhaMatriz; i++)
            {
                if (matrizChamados[i, 0] == chamado.NumeroChamado.ToString())
                {
                    matrizChamados[i, 3] = "Resolvido";
                    break;
                }
            }

            historicoChamadas.Push(chamado);

            Console.WriteLine("Chamado atendido:");
            Console.WriteLine("Número do chamado: " + chamado.NumeroChamado);
            Console.WriteLine("Nome: " + chamado.Nome);
            Console.WriteLine("Problema: " + chamado.Problema);
            Console.WriteLine("Status: Resolvido");
            Console.WriteLine("Prioridade: " + chamado.Prioridade);
        }

        public void ExibirFila()
        {
            if (filaChamado.Count == 0)
            {
                Console.WriteLine("Fila vazia.");
                return;
            }

            foreach (ChamadodeTi.Chamada chamada in filaChamado)
            {
                Console.WriteLine(
                    $"ID: {chamada.NumeroChamado} | Cliente: {chamada.Nome} | Problema: {chamada.Problema} | Prioridade: {chamada.Prioridade}"
                );
            }
        }


        public void OrdenarPorPrioridade()
        {
            if (filaChamado.Count == 0)
            {
                Console.WriteLine("Fila vazia.");
                return;
            }

            filaChamado = new Queue<ChamadodeTi.Chamada>(filaChamado.OrderByDescending(c => c.Prioridade));

            foreach (ChamadodeTi.Chamada chamada in filaChamado)
            {
                Console.WriteLine(
                    $"ID: {chamada.NumeroChamado} | Cliente: {chamada.Nome} | Prioridade: {chamada.Prioridade}"
                );
            }
        }

        public void ExibirHistorico()
        {
            if (historicoChamadas.Count == 0)
            {
                Console.WriteLine("Histórico vazio.");
                return;
            }

            Console.WriteLine("HISTÓRICO DE CHAMADOS:");
            foreach (var chamada in historicoChamadas)
            {
                Console.WriteLine($"ID: {chamada.NumeroChamado} | Cliente: {chamada.Nome} | Problema: {chamada.Problema} | Status: {(chamada.Status ? "Resolvido" : "Pendente")} | Prioridade: {chamada.Prioridade}");
            }
        }

        public void ExibirMatriz()
        {
            if (listaChamados.Count == 0)
            {
                Console.WriteLine("Nenhum chamado registrado.");
                return;
            }


            Console.WriteLine("ID | Cliente | Problema | Status | Prioridade");

            for (int i = 0; i < listaChamados.Count; i++)
            {
                Console.WriteLine(
                    $"{matrizChamados[i, 0]} | {matrizChamados[i, 1]} | {matrizChamados[i, 2]} | {matrizChamados[i, 3]} | {matrizChamados[i, 4]}"
                );
            }
        }

        public void ListarChamado()
        {

            Console.WriteLine("LISTA DE CHAMADOS");

            if (listaChamados.Count == 0)
            {
                Console.WriteLine("Nenhum chamado registrado.");
                return;
            }

            foreach (var chamado in listaChamados)
            {
                Console.WriteLine(
         $"ID: {chamado.NumeroChamado} | Cliente: {chamado.Nome} | Problema: {chamado.Problema} | Status: {(chamado.Status ? "Resolvido" : "Pendente")} | Prioridade: {chamado.Prioridade}");
            }
        }
    }
}