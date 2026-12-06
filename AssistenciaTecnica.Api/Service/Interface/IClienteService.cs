using Api4;
using AssistenciaApi.DTOs;

namespace AssistenciaApi.Service.Interface
{
    public interface IClienteService
    {
        public List<ClienteDTO> Listar();

        public Cliente Mostrar(int id);

        public Task<Cliente_E_ServicoResponseDTO> Criar(CriarOrdemDeServicoDTO dados);

        public bool VerificarTelefone(CriarClienteDto clienteGto);

        public bool VerificarEmail(CriarClienteDto clienteGto);

        public Task<ResponseClienteDTO> Login(LoginClienteDTO login);

    }
}
