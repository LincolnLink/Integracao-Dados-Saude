using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Application.Services.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers;

[ApiController]
[Route("api/observations")]
public class ObservationController : ControllerBase
{
    private readonly IObservationService _service;
    public ObservationController(IObservationService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ObservationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? patient = null)
    {
        // Um filtro vazio, repetido ou inválido nunca pode virar uma consulta sem filtro.
        if (Request.Query.TryGetValue("patient", out var values) &&
            (values.Count != 1 || patient == null || patient == Guid.Empty))
            return BadRequest("Informe um único GUID válido em patient.");

        var items = patient.HasValue
            ? await _service.GetByPatientIdAsync(patient.Value)
            : await _service.GetAllAsync();
        return Ok(ObservationJson.List(items));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ObservationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var item = await _service.GetByIdAsync(id);
        return item == null ? NotFound() : Ok(ObservationJson.Resource(item));
    }

    [HttpGet("by-patient/{patientId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<ObservationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPatientId(Guid patientId) =>
        Ok(ObservationJson.List(await _service.GetByPatientIdAsync(patientId)));

    [HttpGet("by-encounter/{encounterId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<ObservationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEncounterId(Guid encounterId) =>
        Ok(ObservationJson.List(await _service.GetByEncounterIdAsync(encounterId)));

    [HttpPost]
    [ProducesResponseType(typeof(ObservationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateObservationDto dto)
    {
        try
        {
            var item = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, ObservationJson.Resource(item));
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateObservationDto dto)
    {
        try { return await _service.UpdateAsync(id, dto) ? NoContent() : NotFound(); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }
}
