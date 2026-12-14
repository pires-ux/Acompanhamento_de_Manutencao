using Api4;
using AssistenciaApi.Context;
using AssistenciaApi.DTOs;
using AssistenciaApi.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssistenciaApi.Repository
{
    public class ServicoRepository : IServicoRepository
    {
        private readonly AssistenciaContext _context;

        public ServicoRepository(AssistenciaContext context)
        {
            _context = context;
        }


        public async Task<List<ServicoMostraDto>> ClienteListar(int clienteId)
        {
            return await _context.OrdemDeServicos
                .Where(x => x.ClienteId == clienteId)
                .Select(x => new ServicoMostraDto
                {
                    Aparelho = x.Aparelho,
                    Descricao = x.Descrição,
                    Valor = x.Valor,
                    Status = x.Status
                })
                .ToListAsync();
        }

        public async Task Criar(OrdemDeServico ordem)
        {
            _context.OrdemDeServicos.Add(ordem);
            await _context.SaveChangesAsync();
        }


        public async Task<bool> AtualizarServico(AtualizarServicoDTO atualizar)
        {
            var servico = await _context.OrdemDeServicos
                .FirstOrDefaultAsync(x => x.Id == atualizar.Id);

            if (servico == null)
            {
                return false;
            }

            servico.Status = atualizar.Status;
            servico.Valor = atualizar.Valor;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ServicoFuncionarioDTO>> FuncionarioListar()
        {
            var servico = await _context.OrdemDeServicos
                .ToListAsync();
            List<ServicoFuncionarioDTO> mandar = new List<ServicoFuncionarioDTO>();
            foreach(var item in servico)
            {
                var cliente = await _context.Clientes
                    .FirstOrDefaultAsync(x => x.Id == item.ClienteId);
                if (cliente != null)
                {
                    mandar.Add(new ServicoFuncionarioDTO
                    {
                        Id = item.Id,
                        Cliente = cliente.Nome,
                        Aparelho = item.Aparelho,
                        Valor = item.Valor,
                        Data = DateOnly.FromDateTime(item.Data),
                        Status = item.Status,
                        Telefone = cliente.Telefone
                    });
                }
            }
            return mandar;
        }
    }
}