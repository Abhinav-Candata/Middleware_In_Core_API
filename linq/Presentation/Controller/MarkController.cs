using linq.Application.DTOs;
using linq.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MarkController : ControllerBase
{
    private readonly IMarkService _service;

    public MarkController(IMarkService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Add(MarkDto dto)
    {
        _service.AddMark(dto);
        return Ok("Mark Added");
    }
}