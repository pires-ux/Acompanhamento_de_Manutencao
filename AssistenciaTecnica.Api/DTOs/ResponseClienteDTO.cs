using Api4;

namespace AssistenciaApi.DTOs
{
    public class ResponseClienteDTO
    {
        public ClienteDTO? Cliente { get; set; }
        public string? Token { get; set; }
    }
}
