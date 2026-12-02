using KASHOP.BLL.Common;
using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _repo;
        public CategoryService(IGenericRepository<Category> repo)
        {
            _repo = repo;
        }

        public async Task<Result<List<CategoryResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _repo.GetAsync(
                includes: [c=>c.Translations],
                cancellationToken: cancellationToken);
            return Result<List<CategoryResponse>>.Success(categories.Adapt<List<CategoryResponse>>());
            
        }

        public async Task<Result<bool>> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default)
        {

            if (!AreTranslationsValid(request.Translations)) return Result<bool>.Validation([""]);

            var names = request.Translations.Select(n => n.Name.ToLower()).ToList();
            var existing = await _repo.GetOneAsync(
                filter: c => c.Translations.Any(t => names.Contains(t.Name.ToLower()))
                ,cancellationToken: cancellationToken);

            if (existing is not null) return Result<bool>.Conflict(["ther's already a category with this name"]);

            var category = request.Adapt<Category>();
            await _repo.CreateAsync(category, cancellationToken: cancellationToken);
            return Result<bool>.Success(true);
        }

        public async Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _repo.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c=>c.Translations]
                ,cancellationToken: cancellationToken
                );
            if (category is null) return Result<CategoryResponse?>.NotFound(["Category not found"]);

            return Result<CategoryResponse?>.Success(category.Adapt<CategoryResponse>());
        }

        public async Task<Result<bool>> UpdateAsync(CategoryRequest request, int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default) 
        {
            var category = await _repo.GetOneAsync(
                filter: c=>c.Id == id,
                cancellationToken : cancellationToken
                );

            if (category is null) return Result<bool>.NotFound(["Category Not Found"]);

            var hasProducts = await _repo.GetOneAsync(c=>c.Id == id && c.Products.Any());
            if (hasProducts is not null) return Result<bool>.Conflict(["The Category have products"]);

            await _repo.RemoveAsync(category, cancellationToken);
            return Result<bool>.Success(true);
        }
        private static bool AreTranslationsValid(List<CategoryTranslationRequest> translations)
        {

            var languages = translations.Select(x => x.Language).ToList();

            if (languages.Distinct().Count() != languages.Count()) return false;

            return languages.Count() == SupportedLanguages.Languages.Length
                && SupportedLanguages.Languages.All(lang => languages.Contains(lang));
        }
    }
}
