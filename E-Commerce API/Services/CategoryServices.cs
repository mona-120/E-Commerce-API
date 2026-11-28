using AutoMapper;
using E_Commerce.db.Base;
using E_Commerce.db.Entities;
using E_Commerce.lib.Base;
using E_Commerce.lib.DTOs;
using E_Commerce.lib.Exceptions;

namespace E_Commerce_API.Services
{
    public class CategoryServices(IGeneralRepo<Category> category_ , IMapper mapper) : ICategoryService
    {
        public async Task<ResponseDto> AddAsync(CategoryDto newCategory)
        {
                var category = mapper.Map<Category>(newCategory);
                var result = await category_.AddAsync(category);
                if (result > 0)
                    return new ResponseDto(true, "Category Added Successfully");

            return new ResponseDto(false, "Server Can't Add Category");
        }

        public async Task<ResponseDto> DeleteAsync(Guid id)
        {
                var result = await category_.DeleteAsync(id);
                if (result > 0)
                    return new ResponseDto(true, "Category Deleted Successfully");

            return new ResponseDto(false, "Server Can't Delete Category");
        }

        public async Task<IEnumerable<GetCategoryDto>> GetAllAsync()
        {
                var categories = await category_.GetAllAsync();
                if (categories == null || !categories.Any())
                    return [];
                var result = mapper.Map<IEnumerable<GetCategoryDto>>(categories);
                return result;
        }

        public async Task<GetCategoryDto?> GetByIdAsync(Guid id)
        {
                var category = await category_.GetByIdAsync(id);
                var result = mapper.Map<GetCategoryDto>(category);
                return result;
        }

        public async Task<ResponseDto> UpdateAsync(UpdateCategoryDto newCategory)
        {
                var category = await category_.GetByIdAsync(newCategory.Id);
                mapper.Map(newCategory, category);
                var result = await category_.UpdateAsync(category);
                if (result > 0)
                    return new ResponseDto(true, "Category Updated Successfully");

            return new ResponseDto(false, "Server Can't Update Category");
            
        }
    }
}
