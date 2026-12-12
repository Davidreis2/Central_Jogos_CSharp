using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Central_Jogos.Interface.Menu;
using Utilidades;

namespace Central_Jogos.Sistemas;

public class Menu_Sistemas
{
    public static void Iniciar() 
    {
        while(true)
        {
            Transicoes.Limpar();
            //===============MENU===============
            Cores.Azul_Escuro();
            Console.WriteLine("=========================");
            Console.WriteLine("     LOGIN E CADASTRO    ");
            Console.WriteLine("=========================");
            Cores.Resetar();
            //===============OPÇÕES===============
            Cores.Ciano_Escuro();
            Console.WriteLine("[1] Login");
            Console.WriteLine("[2] Cadastro");
            Console.WriteLine("[0] Sair");
            Console.Write("> ");
            
            string entrada = Console.ReadLine();
            int escolha;
            
            bool convertido = int.TryParse(entrada, out escolha);
            
            if (!convertido) 
            {
                Cores.Amarelo_Escuro();
                Console.WriteLine("Digite apenas Números!!");
                Console.WriteLine("\nPressione qualquer tecla......");
                Console.ReadKey(true);
                Cores.Resetar();
                
                continue;
            }
            //===============SWITCH===============
            switch (escolha)
            {
                case 1:
                   if(Login.Entrar())
                   {
                       Menu.Iniciar();
                       return;
                   }
                    break;
                
                case 2:
                    if (Cadastro.Registrar())
                    {
                        Menu.Iniciar();
                        return;
                    }
                    break;
                
                case 0:
                    return;
                    
                default:
                    Cores.Amarelo_Escuro();
                    Console.WriteLine("Opção Inválida!");
                    break;
            }
        }
    }
}
public class Cadastro
{
    public static bool Registrar()
    {
        //===============MENU===============
        Cores.Azul_Escuro();
        Console.WriteLine("\n=========================");
        Console.WriteLine("        CADASTRO          ");
        Console.WriteLine("=========================\n");
        Cores.Ciano_Escuro();
        //===============USUARIO, SENHA E USERNAME===============
        Console.Write("Usuário: ");
        string usuario = Console.ReadLine();
        
        Console.Write("Senha: ");
        string senha = Console.ReadLine();
        
        Console.Write("Username: ");
        string username = Console.ReadLine();
        
        //===============SALVA OS DADOS===============
        Dados_Json novo = new Dados_Json();
        novo.Usuario_Nome = usuario;
        novo.Senha = senha;
        novo.USERNAME = username;
        
        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string arquivo  = $"Dados_{username}.json";
        string pasta    = "/storage/emulated/0/CSharpShell/Projects/Central_Jogos/Central_Jogos/Dados";
        string dados    = JsonSerializer.Serialize(novo, opcoes);

        Directory.CreateDirectory(pasta);              // 1º cria a pasta
        var pasta_dados = Path.Combine(pasta, arquivo); // 2º monta caminho completo
        File.WriteAllText(pasta_dados, dados);          // 3º grava no caminho certo

        Console.WriteLine(Path.GetFullPath(pasta_dados)); // agora imprime o correto
        
        Cores.Verde_Escuro();
        Cores_Fundo.Cinza_Escuro();
        Console.WriteLine($"\nConta criada com Sucesso! Olá {username}\n");
        Cores.Resetar();
        
        Cores.Verde_Escuro();
        Console.Write("Pressione qualquer tecla para continuar.......");
        Console.ReadKey();
        
        return true;
    }
}

public class Login
{
    public static bool Entrar()
    {
        //===============MENU===============
        Cores.Azul_Escuro();
        Console.WriteLine("\n=========================");
        Console.WriteLine("          LOGIN          ");
        Console.WriteLine("=========================\n");
        Cores.Ciano_Escuro();

        //===============USERNAME E SENHA===============
        Console.Write("Username: ");
        string username = Console.ReadLine();

        Cores.Resetar();
                    
        string arquivo  = $"Dados_{username}.json";
        string pasta    = "/storage/emulated/0/CSharpShell/Projects/Central_Jogos/Central_Jogos/Dados";
        var pasta_dados = Path.Combine(pasta, arquivo);
                    
        if (File.Exists(pasta_dados))
        {
            Cores.Ciano_Escuro();
            string dados = File.ReadAllText(pasta_dados);
                        
            Dados_Json usuario = JsonSerializer.Deserialize<Dados_Json>(dados);
            Console.Write("Usuario: ");
            string usuario_login = Console.ReadLine();

            Console.Write("Senha: ");
            string senha_login = Console.ReadLine();
                        
            if ( usuario != null && usuario_login == usuario.Usuario_Nome && senha_login == usuario.Senha)
            {
                Cores.Verde_Escuro();
                Console.WriteLine("\nConta encontrada!");
                Console.WriteLine($"Olá {username}, Seja bem vindo de volta");
                return true;
            }
            else 
            {
                Cores.Vermelho_Escuro();
                Console.WriteLine("\nUsuário ou Senha incorretos\nTente Novamente");
                return false;
            }
            Cores.Resetar();
            // Temporário, até implementar a autenticação.
        }
        else 
        {
            Cores.Vermelho_Escuro();
            Console.WriteLine("O save não existe!");
            return false;
        }
    }
}
public class Dados_Json
{
    public string Usuario_Nome {get; set;} = "";
    public string Senha {get; set;} = "";
    public string USERNAME {get; set;} = "";
}