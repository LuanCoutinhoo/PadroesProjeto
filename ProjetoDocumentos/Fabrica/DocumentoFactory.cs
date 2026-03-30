using ProjetoDocumentos.Documentos;
using System;

namespace ProjetoDocumentos.Fabrica
{
    public class DocumentoFactory
    {
        public static IDocumento CriarDocumento(string tipo)
        {
            return tipo switch
            {
                "1" => new NotaFiscal(),
                "2" => new Relatorio(),
                "3" => new Recibo(),
                _ => throw new ArgumentException("Opção inválida")
            };
        }
    }
}