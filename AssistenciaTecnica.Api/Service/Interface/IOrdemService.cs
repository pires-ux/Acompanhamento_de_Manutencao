using Api4;
using AssistenciaApi.DTOs;

namespace AssistenciaApi.Service.Interface
{
    public interface IOrdemService
    {
        Task<List<ServicoMostraDto>> ClienteListar(int clienteId);
        Task Criar(OrdemDeServico ordem);
        Task<bool> AtualizarServico(AtualizarServicoDTO atualizar);
        Task<List<ServicoFuncionarioDTO>> FuncionarioListar();
    }
}