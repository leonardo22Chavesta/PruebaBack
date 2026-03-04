using Application.Products.Dto;
using Application.Products.Services.Interfaces;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace PruebaBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;

        [HttpGet]
        public async Task<Results<BadRequest, Ok<IReadOnlyList<ProductDto>>>> Get()
        {
            var response = await _productService.FindAllAsync();

            if (response != null) return TypedResults.Ok(response);

            return TypedResults.BadRequest();

        }

        [HttpGet("{id}")]
        public async Task<Results<BadRequest, Ok<ProductDto>>> Get(int id)
        {
            
            var response = await _productService.FindByIdAsync(id);

            return response != null ? TypedResults.Ok(response)  : TypedResults.BadRequest();
            
        }

        [HttpPost]
        public async Task<Results<BadRequest, Ok<OperationResult<ProductDto>>>> Post([FromBody] SaveProductDto request)
        {

            var response = await _productService.CreateAsync(request);

            if (response != null) return TypedResults.Ok(response);

            return TypedResults.BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<Results<BadRequest, Ok<OperationResult<ProductDto>>>> Put(int id, [FromBody] SaveProductDto request)
        {
            var response = await _productService.EditAsync(id, request);

            return response != null  ? TypedResults.Ok(response)  : TypedResults.BadRequest();
           
        }

        [HttpDelete("{id}")]
        public async Task<Results<BadRequest, Ok<OperationResult<ProductDto>>>> Delete(int id)
        {
            var response = await _productService.DisabledAsync(id);

            return response != null ? TypedResults.Ok(response) : TypedResults.BadRequest();
            
        }

        [HttpGet("BusquedaPaginado")]
        public async Task<Results<BadRequest, Ok<PaginadoResponse<ProductDto>>>> BusquedaPaginado([FromQuery] PaginationRequest dto)
        {
            var response = await _productService.BusquedaPaginado(dto);

            return response != null ? TypedResults.Ok(response) : TypedResults.BadRequest();
        }
    }
}
