using Application.Core.Services.Interfaces;
using Application.Products.Dto;
using Domain;

namespace Application.Products.Services.Interfaces
{
    public interface IProductService : ICrudCoreService<ProductDto, SaveProductDto, int>
    {
        Task<PaginadoResponse<ProductDto>> BusquedaPaginado(PaginationRequest dto);
    }
}
