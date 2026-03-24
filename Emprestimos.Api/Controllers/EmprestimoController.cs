using AutoMapper;
using Emprestimos.Application.DTOs;
using Emprestimos.Application.UseCases.Clientes;
using Emprestimos.Application.UseCases.Emprestimos;
using Microsoft.AspNetCore.Mvc;

namespace Emprestimos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmprestimoController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICreateEmprestimoUseCase _emprestimoService;
        private readonly IGetClienteByIdUseCase _getClienteByIdUseCase;

        public EmprestimoController(IMapper mapper, ICreateEmprestimoUseCase emprestimoService, IGetClienteByIdUseCase getClienteByIdUseCase)
        {
            _mapper = mapper;
            _emprestimoService = emprestimoService;
            _getClienteByIdUseCase = getClienteByIdUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmprestimoDTO dto,int id)
        {

            try
            {
                var resultado = await _emprestimoService.AddAsync(dto, id);

                if (!resultado.Success)
                    return BadRequest(new { errors = new[] { resultado.Error } });

                return Created(string.Empty, new { data = resultado.Data });
            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var resultado = await _getClienteByIdUseCase.GetByIdAsync(id);

            if (!resultado.Success)
                return NotFound(new { errors = new[] { resultado.Error } });

            return Ok(new { data = resultado.Data });
        }
    }
}
