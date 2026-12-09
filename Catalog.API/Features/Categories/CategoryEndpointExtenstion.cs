using Catalog.API.Features.Categories.Create;

namespace Catalog.API.Features.Categories;

public static class CategoryEndpointExtenstion
{
     public static void AddCategoryGroupEndpointExtension(this WebApplication app)
     {
          app.MapGroup("api/categories").CreateCategoryGroupItemEndPoint();
     }
     
}