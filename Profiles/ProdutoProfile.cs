using AutoMapper;
using FioTech.Entities;
using FioTech.DTOs;

public class ProdutoProfile : Profile
{
    public ProdutoProfile()
    {
        CreateMap<ProdutoCreateDto, Produto>()
            .ForMember(dest => dest.Quantidade, opt => opt.MapFrom(src => src.QuantidadeInicial));

        CreateMap<Produto, ProdutoDto>();
        CreateMap<MovimentoCreateDto, MovimentoEstoque>();
        CreateMap<MovimentoEstoque, MovimentoDto>();
        CreateMap<Produto, LowStockDto>();
        CreateMap<MovimentoEstoque, MovimentoPeriodoDto>()
            .ForMember(dest => dest.ProdutoNome, opt => opt.MapFrom(src => src.Produto));


        
    }
}
