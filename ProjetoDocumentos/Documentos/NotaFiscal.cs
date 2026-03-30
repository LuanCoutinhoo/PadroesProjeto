using System;

namespace ProjetoDocumentos.Documentos
{
    public class NotaFiscal : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Nota Fiscal gerada");
        }
    }
}