using Api4;
using AssistenciaApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api4.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProblemaController : ControllerBase
    {
        private readonly ServiceOrdem _service;
        private readonly ILogger<ProblemaController> _log;

        public ProblemaController(ServiceOrdem service, ILogger<ProblemaController> log)
        {
            _service = service;
            _log = log;
        }

        [HttpGet("mostrar")]//usado
        [Authorize]
        public async Task<IActionResult> Mostrar()
        {
            _log.LogInformation("mostrando serviços---------------------");
            var idcliente = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var servicos = await _service.ClienteListar(int.Parse(idcliente!));
            return Ok(servicos);
        }


        [HttpPatch("Atualizar")]//usado
        public async Task<IActionResult> Atualizar([FromBody] AtualizarServicoDTO atualizar)
        {
            if (atualizar == null || atualizar.Id <= 0)
            {
                return BadRequest("Informe um ID válido para a ordem.");
            }

            var atualizada = await _service.AtualizarServico(atualizar);
            if (!atualizada)
            {
                return NotFound("Ordem de serviço não encontrada.");
            }

            return Ok("Serviço atualizado.");
        }

        [HttpGet("Funcionario")]
        public async Task<IActionResult> GetResult()
        {
            var servicos = await _service.FuncionarioListar();
            return Ok(servicos);
        }
    }
}