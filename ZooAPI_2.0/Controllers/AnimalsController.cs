
using Microsoft.AspNetCore.Mvc;
using ZooAPI_2._0.Models;

[ApiController]
[Route("api/[controller]")]
public class AnimalsController : ControllerBase
{
    private readonly AnimalService _service;

    public AnimalsController(AnimalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _service.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AnimalDto dto)
    {
        await _service.AddAsync(dto);
        return Ok();
    }
}
