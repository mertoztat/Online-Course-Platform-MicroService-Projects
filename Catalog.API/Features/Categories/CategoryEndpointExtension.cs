using Catalog.API.Features.Categories.Create;

namespace Catalog.API.Features.Categories;

public static class CategoryEndpointExtension
{
     public static void AddCategoryGroupEndpointExtension(this WebApplication app)
     {
          app.MapGroup("api/categories").CreateCategoryGroupItemEndPoint();
     }
     
}