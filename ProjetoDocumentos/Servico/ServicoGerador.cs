using ProjetoDocumentos.Fabrica;
using ProjetoDocumentos.Documentos;

namespace ProjetoDocumentos.Servico
{
    public class ServicoGerador
    {
        public void Executar(string tipo)
        {
            IDocumento documento = DocumentoFactory.CriarDocumento(tipo);
            documento.Gerar();
        }
    }
}