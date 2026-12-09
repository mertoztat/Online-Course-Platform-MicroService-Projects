using System.Net;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace MicroService.Shared.Extension;

public static class EndpointResultExt 
{
  public static IResult ToResult<T>(this ServiceResult<T> result)
  {
    return result.Status switch
    {
      HttpStatusCode.OK => Results.Ok(result),
      HttpStatusCode.Created => Results.Created(result.UrlAsCreated, result),
      HttpStatusCode.NotFound => Results.NotFound(result.Fail!),
      _ => Results.Problem(result.Fail!)
    };
  }  
  
  public static IResult ToResult(this ServiceResult result)
  {
    return result.Status switch
    {
       HttpStatusCode.NoContent => Results.NoContent(), 
       HttpStatusCode.NotFound => Results.NotFound(result.Fail!),
      _ => Results.Problem(result.Fail!)
    };
  } 
}