using AutoMapper;
using Emprestimos.Domain.Entities;
using Emprestimos.Application.DTOs;

namespace Emprestimos.Api.Configurations
{
    public class AutomapperConfig : Profile
    {
        public AutomapperConfig()
        {
            CreateMap<Emprestimo, EmprestimoDTO>().ReverseMap();
        }
    }
}
