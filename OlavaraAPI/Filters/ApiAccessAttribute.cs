using Dapper;
using OlavaraAPI.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Data;

namespace OlavaraAPI.Filters
{
    public class ApiAccessAttribute : Attribute, IAsyncActionFilter
    {
        private readonly DapperContext _context;

        public ApiAccessAttribute(DapperContext context)
        {
            _context = context;
        }

        public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // TODO: Olavara ka access check yahan likhein. Tab tak har request block hogi.
            context.Result = new ForbidResult();
            return Task.CompletedTask;
        }
    }
}
