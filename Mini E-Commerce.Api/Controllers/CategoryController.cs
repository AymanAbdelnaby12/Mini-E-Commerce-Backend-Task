using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_E_Commerce.Api.Dtos;
using Mini_E_Commerce.Core.Entities;
using Mini_E_Commerce.Core.Repositories;
using Mini_E_Commerce.Core.Specifications;

namespace Mini_E_Commerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryController(
            IGenericRepository<Category> categoryRepository,
            IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams paginationParams)
        { 
            var spec = new CategorySpecification(paginationParams);
            var categories = await _categoryRepository.GetAllWithSpecAsync(spec);

            if (categories == null || !categories.Any())
                return NotFound("No categories found.");
             
            var countSpec = new CategoryCountSpecification(paginationParams);
            var totalItems = await _categoryRepository.CountAsync(countSpec);

            var dtos = _mapper.Map<IReadOnlyList<CategoryDto>>(categories);

            return Ok(new Pagination<CategoryDto>(
                paginationParams.PageIndex,
                paginationParams.PageSize,
                totalItems,
                dtos
            ));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound($"Category with ID {id} not found.");
            return Ok(_mapper.Map<CategoryDto>(category));
        }
         
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = _mapper.Map<Category>(dto);
            await _categoryRepository.AddAsync(entity);
            await _categoryRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, _mapper.Map<CategoryDto>(entity));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound($"Category with ID {id} not found.");

            _mapper.Map(dto, category);
            _categoryRepository.UpdateAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound($"Category with ID {id} not found.");

            _categoryRepository.DeleteAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
