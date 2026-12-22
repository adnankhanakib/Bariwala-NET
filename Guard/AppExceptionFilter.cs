using Bariwala.BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Bariwala.Guard
{
    // Turns an AppException thrown in a service into a proper JSON response
    public class AppExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is AppException ex)
            {
                context.Result = new JsonResult(new { message = ex.Message }) { StatusCode = ex.StatusCode };
                context.ExceptionHandled = true;
            }
        }
    }
}
