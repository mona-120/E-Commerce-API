using E_Commerce.lib.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace E_Commerce.lib.Exceptions
{
    public class ExceptionHandlingMiddleware(RequestDelegate _next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            try
            {
                await _next(context);
            }catch(DbUpdateException ex)
            {
                var innerEx = ex.InnerException as SqlException;
                if(innerEx != null)
                {
                    switch(innerEx.Number)
                    {
                        case 2627: // Unique Constraint Violation
                            context.Response.StatusCode = StatusCodes.Status409Conflict;
                            await context.Response.WriteAsJsonAsync(new ResponseDto(false, $"Unique Constraint Violation: {innerEx.Message}"));
                            break;
                        case 515: // Can't accept null Values
                            context.Response.StatusCode = StatusCodes.Status400BadRequest;
                            await context.Response.WriteAsJsonAsync(new ResponseDto(false, $"Can't accept null Values: {innerEx.Message}"));
                            break;
                        case 547: // Foreign Key Constraint Violation
                            context.Response.StatusCode = StatusCodes.Status400BadRequest;
                            await context.Response.WriteAsJsonAsync(new ResponseDto(false, $"Foreign Key Constraint Violation: {innerEx.Message}"));
                            break;
                        default:
                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            await context.Response.WriteAsJsonAsync(new ResponseDto(false, $"There is an Error in the server: {innerEx.Message}"));
                            break;
                    }
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsJsonAsync(new ResponseDto(false, "There is an Error in the server"));
                }
            }
            catch (NotFoundException ex)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(new ResponseDto(false, ex.Message));
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new ResponseDto(false, $"There is an Error in the server: {ex.Message}"));
            }
        }
    }
}
