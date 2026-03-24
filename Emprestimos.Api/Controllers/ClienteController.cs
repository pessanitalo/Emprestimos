using AutoMapper;
using Emprestimos.Application.DTOs;
using Emprestimos.Application.UseCases.Clientes;
using Microsoft.AspNetCore.Mvc;

namespace Emprestimos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ICreateClienteUseCase _emprestimoService;

        public ClienteController(ICreateClienteUseCase emprestimoService)
        {
            _emprestimoService = emprestimoService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClienteDTO dto)
        {

            try
            {
                var resultado = await _emprestimoService.AddAsync(dto);

                if (!resultado.Success)
                    return BadRequest(new { errors = new[] { resultado.Error } });
                return Created(string.Empty, new { data = resultado.Data });
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
