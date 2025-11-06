using API.Dto;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Specifications;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IGenericRepository<Product> _productGenericRepo;
        private readonly IGenericRepository<ProductBrand> _productBrandGenericRepo;
        private readonly IGenericRepository<ProductType> _productTypeGenericRepo;
        private readonly IMapper _mapper;
        public ProductController(IProductRepository productRepository,
            IGenericRepository<Product> productGenericRepo,
            IGenericRepository<ProductBrand> productBrandGenericRepo,
            IGenericRepository<ProductType> productTypeGenericRepo,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _productGenericRepo = productGenericRepo;
            _productBrandGenericRepo = productBrandGenericRepo;
            _productTypeGenericRepo = productTypeGenericRepo;
            _mapper = mapper;
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetProducts()
        {
            var spec=new ProductithTypesAndBrandsSpecification();
            var products = await _productGenericRepo.ListAsync(spec);
            return Ok(_mapper.Map<IReadOnlyList<Product>,IReadOnlyList<ProductToReturnDto>>(products));
        }
        [HttpGet(("[action]/{id}"))]
        public async Task<IActionResult> GetProduct(int id)
        {
            var spec = new ProductithTypesAndBrandsSpecification(id);   
            var product = await _productGenericRepo.GetEntityWithSpecAsync(spec);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<Product,ProductToReturnDto>(product));
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetProductBrands()
        {
            
            return Ok(await _productBrandGenericRepo.ListAllAsync());
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetProductTypes()
        {
           
            return Ok(await _productTypeGenericRepo.ListAllAsync());
        }
    }
}
