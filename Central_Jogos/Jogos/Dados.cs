
using System;
using System.Threading;
using Utilidades;

namespace Central_Jogos.Jogos.dados;

public class Dados
{
    static Random aleatorio = new Random();

    public static int d4()
    {
        return aleatorio.Next(1, 5);
    }

    public static int d6()
    {
        return aleatorio.Next(1, 7);
    }

    public static int d8()
    {
        return aleatorio.Next(1, 9);
    }

    public static int d10()
    {
        return aleatorio.Next(1, 11);
    }

    public static int d12()
    {
        return aleatorio.Next(1, 13);
    }

    public static int d20()
    {
        return aleatorio.Next(1, 21);
    }

    public static void Jogar()
    {
        while (true)
        {
            Console.Clear();

            Cores.Azul();
            Console.WriteLine("====================");
            Console.WriteLine("        DADOS       ");
            Console.WriteLine("====================");

            Cores.Ciano_Escuro();
            Console.WriteLine("[1] D4");
            Console.WriteLine("[2] D6");
            Console.WriteLine("[3] D8");
            Console.WriteLine("[4] D10");
            Console.WriteLine("[5] D12");
            Console.WriteLine("[6] D20");
            Console.WriteLine("[0] Sair");
            Cores.Verde();
            Console.Write("\nEscolha: ");
            int escolha = int.Parse(Console.ReadLine());

            int resultado = 0;

            switch (escolha)
            {
                case 1: resultado = d4(); break;
                case 2: resultado = d6(); break;
                case 3: resultado = d8(); break;
                case 4: resultado = d10(); break;
                case 5: resultado = d12(); break;
                case 6: resultado = d20(); break;

                case 0:
                    return;

                default:
                    Cores.Amarelo_Escuro();
                    Console.WriteLine("Opção inválida!");
                    Console.ReadKey();
                    continue;
            }

            
            Cores.Verde();
            Console.WriteLine("Rolando dados......");
            Thread.Sleep(2000);
            Console.Write("O resultado foi: ");
            Cores.Vermelho_Escuro();
            Console.WriteLine($"{resultado}\n");
            Cores.Resetar();
            
            while (true) {
                Cores.Verde();
                Console.WriteLine("[1] Rolar novamente");
                Console.WriteLine("[0] Voltar ao menu");

                Console.Write("\nEscolha: ");
                int escolha_2 = int.Parse(Console.ReadLine());
            
                switch (escolha_2)
                {
                    case 1:
                        Transicoes.Limpar();
                        Console.WriteLine("\nRolando Dado.........");
                        Thread.Sleep(2000);

                        switch (escolha)
                        {
                            case 1: resultado = d4(); break;
                            case 2: resultado = d6(); break;
                            case 3: resultado = d8(); break;
                            case 4: resultado = d10(); break;
                            case 5: resultado = d12(); break;
                            case 6: resultado = d20(); break;
                        }

                        Console.Write("O resultado foi: ");
                        Cores.Vermelho_Escuro();
                        Console.WriteLine($"{resultado}\n");
                        Cores.Resetar();
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        break;
                
                }
            }
        }
    }
}
