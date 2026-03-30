using System;

namespace ProjetoDocumentos.Documentos
{
    public class Recibo : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Recibo gerado");
        }
    }
}