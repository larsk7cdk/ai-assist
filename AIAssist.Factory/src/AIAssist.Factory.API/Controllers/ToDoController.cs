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
            // Valider request og throw exception hivs ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            return Created($"/todo/id", new { id = 1 });
        }

        /// <summary>
        ///     Opdater To-Do
        /// </summary>
        [HttpPut]
        [ProducesResponseType(200)]
        public async Task<IActionResult> UpdateAsync(
            [FromServices] IValidator<ToDoUpdateRequest> validator,
            [FromBody] ToDoUpdateRequest request,
            CancellationToken cancellationToken)
        {
            // Valider request og throw exception hivs ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            if (request.Id == 99999)
                return NotFound();

            return Ok(new { id = request.Id });
        }

        /// <summary>
        ///     Slet To-Do
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> DeleteAsync(
            [FromServices] IValidator<ToDoDeleteRequest> validator,
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var request = new ToDoDeleteRequest { Id = id };

            // Valider request og throw exception hivs ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            if (request.Id == 99999)
                return NotFound();

            return Ok();
        }

        /// <summary>
        ///     Hent detaljer for en To-Do
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ToDoResponse), 200)]
        public async Task<IActionResult> GetDetailsAsync(
            [FromServices] IValidator<ToDoReadDetailsRequest> validator,
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var request = new ToDoReadDetailsRequest { Id = id };

            // Valider request og throw exception hivs ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            return Ok();
        }

        /// <summary>
        ///     Hent alle To-Do
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ToDoResponse>), 200)]
        public async Task<IActionResult> GetAllAsync(
            [FromServices] IValidator<ToDoReadAllRequest> validator,
            CancellationToken cancellationToken)
        {
            var request = new ToDoReadAllRequest();

            // Valider request og throw exception hivs ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            return Ok();
        }
    }
}