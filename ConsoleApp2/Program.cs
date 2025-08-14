using System.Diagnostics;

namespace ConsoleApp2
{
    internal class Program
    {

        // amo meu mozao
        static void Main()
        {
            Random rand = new Random();

            Console.WriteLine("Vetor com 25 números aleatórios");

            int[] vetor25 = new int[25];

            for (int i = 0; i < vetor25.Length; i++)
            {
                vetor25[i] = rand.Next(1, 101);
            }

            int alvo1 = vetor25[rand.Next(vetor25.Length)];

            Console.WriteLine("Número a ser buscado: " + alvo1);

            Stopwatch sw = Stopwatch.StartNew();
            int pos1 = -1;
            for (int i = 0; i < vetor25.Length; i++)
            {
                if (vetor25[i] == alvo1)
                {
                    pos1 = i;
                    break;
                }
            }
            sw.Stop();

            Console.WriteLine("Número " + alvo1 + " encontrado na posição " + pos1);
            Console.WriteLine("Tempo da pesquisa sequencial: " + sw.Elapsed.TotalMilliseconds + " ms");

            Console.WriteLine("\nVetor com 250 números aleatórios");

            int[] vetor250 = new int[250];
            for (int i = 0; i < vetor250.Length; i++)
            {
                vetor250[i] = rand.Next(1, 1001);
            }

            int alvo2 = vetor250[rand.Next(vetor250.Length)];
            Console.WriteLine("Número a ser buscado: " + alvo2);

            sw.Restart();
            int posSeq = -1;
            for (int i = 0; i < vetor250.Length; i++)
            {
                if (vetor250[i] == alvo2)
                {
                    posSeq = i;
                    break;
                }
            }
            sw.Stop();
            double tempoSeq = sw.Elapsed.TotalMilliseconds;

            Array.Sort(vetor250);

            sw.Restart();
            int posBin = PesquisaBinaria(vetor250, alvo2);
            sw.Stop();
            double tempoBin = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine("\nResultados da busca no vetor de 250 números:");
            Console.WriteLine("Sequencial: posição " + posSeq + ", tempo = " + tempoSeq.ToString("F4") + " ms");
            Console.WriteLine("Binária:  posição " + posBin + ", tempo = " + tempoBin.ToString("F4") + " ms");
        }

        static int PesquisaBinaria(int[] vetor, int alvo)
        {
            int inicio = 0;
            int fim = vetor.Length - 1;

            while (inicio <= fim)
            {
                int meio = (inicio + fim) / 2;

                if (vetor[meio] == alvo)
                    return meio;
                else if (vetor[meio] < alvo)
                    inicio = meio + 1;
                else
                    fim = meio - 1;
            }

            return -1;
        }
      }
    }
    