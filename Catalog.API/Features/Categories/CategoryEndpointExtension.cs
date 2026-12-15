using Catalog.API.Features.Categories.Create;
using Catalog.API.Features.Categories.Delete;
using Catalog.API.Features.Categories.GetAll;
using Catalog.API.Features.Categories.GetById;
using Catalog.API.Features.Categories.Update;

namespace Catalog.API.Features.Categories;

public static class CategoryEndpointExtension
{
     public static void AddCategoryGroupEndpointExtension(this WebApplication app)
     {
          app.MapGroup("api/categories")
               .WithTags("Categories")
               .CreateCategoryGroupItemEndPoint()
               .GetAllCategoryGroupItemEndpoint()
               .GetByIdCategoryGroupItemEndpoint()
               .UpdateCategoryGroupItemEndpoint()
               .DeleteCategoryGroupItemEndpoint();
     }
     
}