using System;
using ProjetoDocumentos.Servico;

class Program
{
    static void Main(string[] args)
    {
        var servico = new ServicoGerador();

        Console.WriteLine("Escolha o tipo de documento:");
        Console.WriteLine("1 - Nota Fiscal");
        Console.WriteLine("2 - Relatório");
        Console.WriteLine("3 - Recibo");
        Console.Write("Opção: ");

        string opcao = Console.ReadLine() ?? "";

        try
        {
            servico.Executar(opcao);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: { ex.Message }");
        }
    }
}