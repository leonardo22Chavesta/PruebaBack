using Application.Core.Services.Interfaces;
using Application.Exceptions;
using Application.Products.Dto;
using Application.Products.Services.Interfaces;
using AutoMapper;
using Azure;
using Domain;
using Infraestructure.Repositories.Interfaces;

namespace Application.Products.Services
{
    public class ProductService(IMapper mapper, IProductRepositorio banksListRepositorio, ICoreMethodService coreMethodService) : IProductService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IProductRepositorio _productRepositorio = banksListRepositorio;
        private readonly ICoreMethodService _coreMethodService = coreMethodService;
        public async Task<PaginadoResponse<ProductDto>> BusquedaPaginado(PaginationRequest dto)
        {
            var rs = await _productRepositorio.BusquedaPaginado(dto);

            var rsMapp = _mapper.Map<ICollection<ProductDto>>(rs.Data);

            foreach (var item in rsMapp)
            {
                var discount = await _coreMethodService.GetDiscountAsync(item.ProductId);
                item.Discount = discount;
                item.FinalPrice = _coreMethodService.CalculateFinalPrice(item.Price, discount);
                item.StatusName = _coreMethodService.GetStatusName(item.Status);
            }

            var response = new PaginadoResponse<ProductDto>(rsMapp, rs.Meta);

            return response;
        }

        public async Task<OperationResult<ProductDto>> CreateAsync(SaveProductDto saveDto)
        {
            
            var product = _mapper.Map<Product>(saveDto);

            product.Status = 1;

            await _productRepositorio.SaveAsync(product);


            var discount = await _coreMethodService.GetDiscountAsync(product.ProductId);

            var response = _mapper.Map<ProductDto>(product);

            response.Discount = discount;
            response.FinalPrice = _coreMethodService.CalculateFinalPrice(product.Price, discount);
            response.StatusName = _coreMethodService.GetStatusName(product.Status);

            return new OperationResult<ProductDto>()
            {
                State = true,
                Data = response,
                Message = "creado con exito"
            };
        }

        public async Task<OperationResult<ProductDto>> DisabledAsync(int id)
        {
            Product product = await _productRepositorio.FindByIdAsync(id) ?? throw new NotFoundCoreException("Producto no encontrado para el id " + id);
            
            product.Status = 0;
            
            await _productRepositorio.SaveAsync(product);

            var discount = await _coreMethodService.GetDiscountAsync(product.ProductId);

            var response = _mapper.Map<ProductDto>(product);

            response.StatusName = _coreMethodService.GetStatusName(product.Status);
            response.FinalPrice = _coreMethodService.CalculateFinalPrice(product.Price, discount);
            response.StatusName = _coreMethodService.GetStatusName(product.Status);

            return new OperationResult<ProductDto>()
            {
                State = true,
                Data = response,
                Message = "Cambio de estado con exito"
            };
        }

        public async Task<OperationResult<ProductDto>> EditAsync(int id, SaveProductDto saveDto)
        {
            Product product = await _productRepositorio.FindByIdAsync(id) ?? throw new NotFoundCoreException("Producto no encontrado para el id " + id);

            _mapper.Map(saveDto, product);

            await _productRepositorio.SaveAsync(product);
            
            var discount = await _coreMethodService.GetDiscountAsync(product.ProductId);
            var response = _mapper.Map<ProductDto>(product);

            response.StatusName = _coreMethodService.GetStatusName(product.Status);
            response.Discount = discount;
            response.FinalPrice = _coreMethodService.CalculateFinalPrice(product.Price, discount);
            
            return new OperationResult<ProductDto>
            {
                Data = response,
                Message = "actualizado con éxito",
                State = true
            };
        }

        public async Task<IReadOnlyList<ProductDto>> FindAllAsync()
        {
            var products = await _productRepositorio.FindAllAsync();
            
            var dtos = _mapper.Map<List<ProductDto>>(products);

            foreach (var dto in dtos)
            {
                var discount = await _coreMethodService.GetDiscountAsync(dto.ProductId);

                dto.StatusName = _coreMethodService.GetStatusName(dto.Status);
                dto.FinalPrice = _coreMethodService.CalculateFinalPrice(dto.Price, discount);
                dto.StatusName = _coreMethodService.GetStatusName(dto.Status);
            }

            return dtos;
        }

        public async Task<ProductDto> FindByIdAsync(int id)
        {
            Product product = await _productRepositorio.FindByIdAsync(id) ?? throw new NotFoundCoreException("Producto no encontrado para el id " + id);

            var discount = await _coreMethodService.GetDiscountAsync(product.ProductId);

            var dto = _mapper.Map<ProductDto>(product);

            dto.StatusName = _coreMethodService.GetStatusName(product.Status);
            dto.Discount = discount;
            dto.FinalPrice = _coreMethodService.CalculateFinalPrice(product.Price, discount);
            
            return _mapper.Map<ProductDto>(dto);
        }



        
    }
}
