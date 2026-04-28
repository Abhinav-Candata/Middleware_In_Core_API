using Microsoft.AspNetCore.Mvc;
using linq.Application.Interfaces;
using linq.Application.DTOs;
using linq.Application.Services;

[ApiController]
[Route("api/[controller]")]

public class SubjectController : ControllerBase
{
    private readonly ISubjectService _service;
    public SubjectController(ISubjectService service)
    {
        _service = service;
    }
    [HttpPost]
    public IActionResult Add(SubjectDto dto)
    {
        _service.AddSubject(dto);
        return Ok("subject inserted");
    }

}

