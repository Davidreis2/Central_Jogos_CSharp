
using System;
using System.Threading;
using Central_Jogos.Jogos.Adivinha_Numeros;
using Central_Jogos.Jogos.dados;
using Central_Jogos.Sistemas;
using Utilidades;

namespace Central_Jogos.Interface.Menu;

public class Menu
{
    public static void Iniciar()
    {
        Console.Title = "Central_Jogos | Menu Principal";

        while (true)
        {
            Transicoes.Limpar();
            Cores.Azul_Escuro();
            Console.WriteLine("===========================");
            Console.WriteLine("     CENTRAL DE JOGOS      ");
            Console.WriteLine("===========================\n");

            Cores.Resetar();

            //==============OPÇÕES===============
            Cores.Ciano();
            Console.WriteLine("[1] Adivinha Números");
            Console.WriteLine("[2] Jogar Dados");
            Console.WriteLine("[0] Sair");
            Console.Write("> ");

            //==============SWITCH===============

            if (!int.TryParse(Console.ReadLine(), out int opcao))
            {
                Cores.Amarelo_Escuro();
                Console.WriteLine("\nDigite uma opção válida!\n");
                Cores.Resetar();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    Console.Title = "Central de Jogos | Adivinha Numeros";
                    Adivinha_Numero.Jogar();
                    Thread.Sleep(1500);
                    Console.Clear();
                    break;

                case 2:
                    Console.Title = "Central de Jogos | Jogar Dados";
                    Dados.Jogar();
                    break;
                
                case 0:
                    Console.WriteLine("Obrigado por utilizar o Central_Jogos!");
                    Console.WriteLine("Pressione ENTER para sair...");

                    while (Console.ReadKey(true).Key != ConsoleKey.Enter)
                    {
                    }

                    return;

                default:
                    Cores.Amarelo_Escuro();
                    Console.WriteLine("\nOpção inexistente!\n");
                    Cores.Resetar();
                    break;
            }
        }
    }
}
