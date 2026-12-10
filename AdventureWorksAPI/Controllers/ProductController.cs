using AdventureWorksAPI.DTOs;
using AdventureWorksAPI.DTOs.Product;
using AdventureWorksAPI.Models;
using AdventureWorksAPI.Repository;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponse<ProductResponseDto>>> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1)
                return BadRequest("Page number must be greater than 0.");

            if (pageSize < 1 || pageSize > 100)
                return BadRequest("Page size must be between 1 and 100.");

            var (products, totalCount) =
                await _unitOfWork.Products.GetPagedAsync(
                    pageNumber,
                    pageSize,
                    p => p.ProductId);

            var productDtos = products.Select(_mapper.Map<ProductResponseDto>);

            var response = new PagedResponse<ProductResponseDto>
            {
                Items = productDtos,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResponseDto>> GetProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(_mapper.Map<ProductResponseDto>(product));
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto dto)
        {
            if (await _unitOfWork.Products.ExistsAsync(p => p.Name == dto.Name))
            {
                return Conflict(new
                {
                    message = "A product with the same name already exists."
                });
            }

            if (await _unitOfWork.Products.ExistsAsync(p => p.ProductNumber == dto.ProductNumber))
            {
                return Conflict(new
                {
                    message = "A product with the same product number already exists."
                });
            }

            Product product = _mapper.Map<Product>(dto);

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            ProductResponseDto productResponseDto =
                _mapper.Map<ProductResponseDto>(product);

            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.ProductId },
                productResponseDto
            );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            if (await _unitOfWork.Products.ExistsAsync(p => p.Name == dto.Name && p.ProductId != id))
            {
                return Conflict(new
                {
                    message = "A product with the same name already exists."
                });
            }
            if (await _unitOfWork.Products.ExistsAsync(p => p.ProductNumber == dto.ProductNumber && p.ProductId != id))
            {
                return Conflict(new
                {
                    message = "A product with the same product number already exists."
                });
            }
            _mapper.Map(dto, product);
            await _unitOfWork.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return NoContent();
        }
    }
}
