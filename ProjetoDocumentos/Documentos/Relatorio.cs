using System;

namespace ProjetoDocumentos.Documentos
{
    public class Relatorio : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Relatório gerado");
        }
    }
}