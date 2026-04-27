using PedraPapelTesoura.ConsoleApp.Entidades;

namespace PedraPapelTesoura.ConsoleApp;

class Program
{ 
    static void Main()
    {
        while (true)
        {
            int escolhaJogador = Jogador.ObterEscolhaJogador();

            int escolhaComputador = Computador.ObterEscolhaComputador();

            JogoPedraPapelTesoura.CompararEscolhas(escolhaJogador, escolhaComputador);
            
            Console.WriteLine("\n##############################");
            Console.Write("Deseja continuar? (s/N) -> ");
            string? opcao = Console.ReadLine().ToUpper();

            if (opcao != "S")
                break;
        }
    }

}
