using AIAssist.Factory.API.DTOs;
using AIAssist.Factory.API.Mappers;
using AIAssist.Factory.Application.Services.ToDo;
using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.API.Controllers;
using AIAssist.Shared.Application.Interfaces;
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
            [FromKeyedServices(ToDoFromKeyedServices.Create)]IRequestHandler<ToDoModel, int> requestService,
            CancellationToken cancellationToken)
        {
            // Valider request og throw exception hvis ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var model = request.ToModel();

            var result = await requestService.InvokeAsync(model, cancellationToken);

            return Created($"/todo/id", new { id = result });
        }

        /// <summary>
        ///     Opdater To-Do
        /// </summary>
        [HttpPut]
        [ProducesResponseType(200)]
        public async Task<IActionResult> UpdateAsync(
            [FromServices] IValidator<ToDoUpdateRequest> validator,
            [FromBody] ToDoUpdateRequest request,
            [FromKeyedServices(ToDoFromKeyedServices.Update)]IRequestHandler<ToDoModel, int> requestService,
            CancellationToken cancellationToken)
        {
            // Valider request og throw exception hvis ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var model = request.ToModel();

            var result = await requestService.InvokeAsync(model, cancellationToken);

            return Ok(new { id = result });
        }

        /// <summary>
        ///     Slet To-Do
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> DeleteAsync(
            [FromServices] IValidator<ToDoDeleteRequest> validator,
            [FromRoute] int id,
            [FromKeyedServices(ToDoFromKeyedServices.Delete)]IRequestHandler<ToDoModel> requestService,
            CancellationToken cancellationToken)
        {
            var request = new ToDoDeleteRequest { Id = id };

            // Valider request og throw exception hvis ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var model = request.ToModel();
            
            await requestService.InvokeAsync(model, cancellationToken);
            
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
            [FromKeyedServices(ToDoFromKeyedServices.ReadDetails)]IRequestHandler<ToDoModel, ToDoModel> requestService,
            CancellationToken cancellationToken)
        {
            var request = new ToDoReadDetailsRequest { Id = id };

            // Valider request og throw exception hvis ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);
            
            var model = request.ToModel();
            
            var result = await requestService.InvokeAsync(model, cancellationToken);
            
            var response = result.ToResponse();
            
            return Ok(response);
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

            // Valider request og throw exception hvis ej validt
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            return Ok();
        }
    }
}