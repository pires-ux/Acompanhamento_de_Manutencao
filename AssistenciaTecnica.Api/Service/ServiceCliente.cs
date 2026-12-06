using AssistenciaApi;
using AssistenciaApi.DTOs;
using AssistenciaApi.Repository.Interface;
using AssistenciaApi.Service.Interface;
using BCrypt.Net;
using MySqlX.XDevAPI;


namespace Api4
{
    public class ServiceCliente : IClienteService
    {
        private readonly IClienteRepository _repository;
        private readonly ILogger<ServiceCliente> _log;
        private readonly TokenService _token;

        List<Cliente> clientes = new List<Cliente>();
        public ServiceCliente(IClienteRepository repository, ILogger<ServiceCliente> log, TokenService token)
        {
            _token = token;
            _log = log;
            _repository = repository;
        }

        public List<ClienteDTO> Listar()
        {
            var clientes = _repository.Listar();
            return clientes.Select(c => new ClienteDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                Telefone = c.Telefone,
                Email = c.Email
            }).ToList();
        }

        public Cliente Mostrar(int id)
        {
            return _repository.Mostrar(id);
        }

        public async Task<Cliente_E_ServicoResponseDTO> Criar(CriarOrdemDeServicoDTO dados)
        {   
            if (await _repository.VerificarEmail(dados.Cliente.Email))
            {
                return null!;
            }
            if (await _repository.VerificarTelefone(dados.Cliente.Telefone))
            {
                return null!;
            }
            var service = _repository.Criar(dados);
            LoginClienteDTO login = new LoginClienteDTO
            {
                Email = dados.Cliente.Email
            };

            var clienteLogado = await _repository.Login(login);
            return new Cliente_E_ServicoResponseDTO
            {
                cliente = clienteLogado,
                ordemDeServico = service
            };
        }

        public bool VerificarTelefone(CriarClienteDto clienteGto)
        { 
            if(clientes.Any(c => c.Telefone == clienteGto.Telefone))
            {
                return true;
            }
            
            return false;
        }

        public bool VerificarEmail(CriarClienteDto clienteGto)
        {
            if (clientes.Any(c => c.Email == clienteGto.Email))
            {
                return true;
            }
            return false;
        }

        public async Task<ResponseClienteDTO> Login(LoginClienteDTO login)
        {
            Cliente cliente = await _repository.Login(login);
            if (cliente == null)
            {
                _log.LogDebug("cliente não encontrado");
                return null!;
            }


            var token = _token.GetToken(cliente!);
            
            _log.LogInformation("cliente encontrado");
            return new ResponseClienteDTO
            {
                Cliente = new ClienteDTO
                {
                    Id = cliente.Id,
                    Nome = cliente.Nome,
                    Email = cliente.Email,
                    Telefone = cliente.Telefone
                },
                Token = token
            };

        }

    }
}
