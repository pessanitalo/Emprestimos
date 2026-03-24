using AutoMapper;
using Emprestimos.Application.UseCases.Parcelas;
using Microsoft.AspNetCore.Mvc;

namespace Emprestimos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoletoController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IGenerateParcelasUseCase _emprestimoService;

        public BoletoController(IMapper mapper, IGenerateParcelasUseCase emprestimoService)
        {
            _mapper = mapper;
            _emprestimoService = emprestimoService;
        }

        //[HttpPost]
        //public async Task<IActionResult> Create(decimal valorTotal, int quantidadeParcelas)
        //{

        //    try
        //    {
        //        var resultado = await _emprestimoService.ExecuteAsync(valorTotal, quantidadeParcelas);

        //        if (!resultado.Success)
        //            return BadRequest(new { errors = new[] { resultado.Error } });

        //        return Created(string.Empty, new { data = resultado.Data });
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //}
    }
}
