using AIAssist.Factory.API.DTOs;
using AIAssist.Shared.API.Controllers;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace AIAssist.Factory.API.Controllers
{
    public class ToDoController : AppControllerBase
    {
        /// <summary>
        ///     Opret ny To-Do
        /// </summary>
        [HttpPost]
        [ProducesResponseType(201)]
        public async Task<IActionResult> CreateAsync(
            [FromServices] IValidator<ToDoCreateRequest> validator,
            [FromBody] ToDoCreateRequest request,
            CancellationToken cancellationToken)
        {
            // Validate request and throw exception if invalid
            await validator.ValidateAndThrowAsync(request, cancellationToken);
            
            

            return Created($"/todo/id", new { id = 1 });
        }
    }
}