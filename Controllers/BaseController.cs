using investify.Data;
using Microsoft.AspNetCore.Mvc;

namespace investify.Controllers;

public abstract class BaseController : ControllerBase
{
    protected readonly AppDbContext _context;
    public BaseController(AppDbContext context)
    {
        _context = context;
    }

    protected BaseController()
    {
        // Allow DI to inject via derived constructors without throwing
    }
}