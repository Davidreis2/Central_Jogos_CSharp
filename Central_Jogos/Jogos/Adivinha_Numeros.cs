using System;
using Utilidades;

namespace Central_Jogos.Jogos.Adivinha_Numeros;

class Adivinha_Numero {
    public static void Jogar() {
        
        Random aleatorio = new Random();
        int numero_secreto = aleatorio.Next(1, 101);
        Cores.Azul();
        Console.WriteLine("\nADIVINHE O NUMERO SECRETO\n");
        int tentativas = 0;
        Cores.Resetar();
        //ESCOLHE O NUMERO ENTRE 1 E 100
        
        while (true) {
           Console.Write("Digite um número\n> ");
           if (!int.TryParse(Console.ReadLine(), out int chute_numero)) {
               Cores.Amarelo_Escuro();
               Console.WriteLine("\nDigite um número válido!\n");
               Cores.Resetar();
               continue;
           }
           
           if (chute_numero < numero_secreto) {
               tentativas++;
               Console.WriteLine($"Muito Baixo!\nTentativas: {tentativas}\n");
           }
           else if (chute_numero > numero_secreto) {
               tentativas++;
               Console.WriteLine($"Muito Alto!\nTentativas: {tentativas}\n");
           }
           else {
               Cores.Verde_Escuro();
               tentativas++;
               Console.WriteLine($"\nPARABÉNS VOCE ACERTOU O NUMERO SECRETO! COM {tentativas} TENTATIVAS");
               Cores.Resetar();
               break;
           }
        }
    }
}