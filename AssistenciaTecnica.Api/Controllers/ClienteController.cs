using AssistenciaApi.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api4.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly ServiceCliente _service;
        private readonly ILogger<ClienteController> _log;
        public ClienteController(ServiceCliente service, ILogger<ClienteController> log)
        {
            _service = service;
            _log = log;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_service.Listar());
        }

        [HttpGet("{id:int}")]
        public IActionResult EncontrarUsuario(int id)
        {
            var cliente = _service.Mostrar(id);
            if (cliente == null)
            {
                return NotFound("Cliente não encontrado.");
            }

            return Ok(cliente);
        }

        [HttpPost("CriarComServico")]//usado
        public async Task<IActionResult> CriarComServico([FromBody] CriarOrdemDeServicoDTO dados)
        {
            if (dados?.Cliente == null)
            {
                _log.LogDebug("Nulo---------------------------------------------------");
                return BadRequest("Os dados do cliente são obrigatórios.");
            }

            var cliente = await _service.Criar(dados);
            if (cliente == null)
            {
                _log.LogDebug("email ou senha já cadastrado--------------------------------------------------------------");
                return Conflict("E-mail ou telefone já cadastrado.");
            }

            _log.LogInformation("feito----------------------------------------------------------");
            return Ok(cliente);
        }

        [HttpPost("login")]//usado
        public async Task<IActionResult> Login([FromBody] LoginClienteDTO login)
        {

            if (login == null || string.IsNullOrWhiteSpace(login.Email))
            {
                return BadRequest("Informe um e-mail válido.");
            }
            var cliente = await _service.Login(login);
            if (cliente != null)
            {
                return Ok(cliente);
            }

            return Unauthorized("E-mail inválido.");
        }
    }
}