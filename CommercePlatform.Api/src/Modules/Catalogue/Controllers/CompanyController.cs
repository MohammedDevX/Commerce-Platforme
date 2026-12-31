using Catalogue.Application.Common.Models;
using Catalogue.Application.Companies.Command.Create;
using Catalogue.Application.Companies.Commands.Activate;
using Catalogue.Application.Companies.Commands.Deactivate;
using Catalogue.Application.Companies.Commands.Update;
using Catalogue.Application.Companies.Queries.GetCompanies;
using Catalogue.Application.Companies.Queries.GetCompanyById;
using CommercePlatform.Api.src.Modules.Catalogue.Dtos.Requests.Companies;
using Microsoft.AspNetCore.Mvc;

namespace CommercePlatform.Api.src.Modules.Catalogue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly CreateCompanyHandler _createCompanyHandler;
        private readonly GetCompanyByIdHandler _getCompanyByIdHandler;
        private readonly GetCompaniesHandler _getCompaniesHandler;
        private readonly UpdateCompanyHandler _updateCompanyHandler;
        private readonly DeactivateCompanyHandler _deactivateCompanyHandler;
        private readonly ActivateCompanyHandler _activateCompanyHandler;

        public CompanyController(
            CreateCompanyHandler createCompanyHandler,
            GetCompanyByIdHandler getCompanyByIdHandler,
            GetCompaniesHandler getCompaniesHandler,
            UpdateCompanyHandler updateCompanyHandler,
            DeactivateCompanyHandler deactivateCompanyHandler,
            ActivateCompanyHandler activateCompanyHandler)
        {
            _createCompanyHandler = createCompanyHandler;
            _getCompanyByIdHandler = getCompanyByIdHandler;
            _getCompaniesHandler = getCompaniesHandler;
            _updateCompanyHandler = updateCompanyHandler;
            _deactivateCompanyHandler = deactivateCompanyHandler;
            _activateCompanyHandler = activateCompanyHandler;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyDetailsDto>> GetCompanyById(Guid id, CancellationToken ct)
        {
            var query = new GetCompanyByIdQuery(id);
            var result = await _getCompanyByIdHandler.Handle(query, ct);

            return result.Match<ActionResult>(
                company => Ok(company),
                err => NotFound(new { err.Code, err.Message }));
        }

        [HttpGet]
        public async Task<ActionResult<PageResult<CompanyListItemDto>>> GetAll(
            [FromQuery] GetCompaniesQuery query,
            CancellationToken ct)
        {
            var result = await _getCompaniesHandler.Handle(query, ct);

            return result.Match<ActionResult>(
                companies => Ok(companies),
                err => BadRequest(new { err.Code, err.Message }));
        }

        [HttpPost]
        public async Task<ActionResult> AddCompany(CreateCompanyRequestDto dto, CancellationToken ct)
        {
            var command = new CreateCompanyCommand(dto.Name);
            var result = await _createCompanyHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                company => CreatedAtAction(nameof(GetCompanyById), new { id = company.Id }, company),
                err => BadRequest(new { err.Code, err.Message }));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateCompanyRequestDto dto, CancellationToken ct)
        {
            var command = new UpdateCompanyCommand(id, dto.Name);
            var result = await _updateCompanyHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Company.NotFound" => NotFound(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult> Deactivate(Guid id, CancellationToken ct)
        {
            var command = new DeactivateCompanyCommand(id);
            var result = await _deactivateCompanyHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Company.NotFound" => NotFound(new { err.Code, err.Message }),
                    "Company.AlreadyDeactivated" => Conflict(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpPatch("{id}/activate")]
        public async Task<ActionResult> Activate(Guid id, CancellationToken ct)
        {
            var command = new ActivateCompanyCommand(id);
            var result = await _activateCompanyHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Company.NotFound" => NotFound(new { err.Code, err.Message }),
                    "Company.AlreadyActivated" => Conflict(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }
    }
}
