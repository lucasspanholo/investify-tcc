using investify.Data;
using Microsoft.AspNetCore.Mvc;

namespace investify.Controllers;

public abstract class BaseController : ControllerBase
{
    private readonly AppDbContext _context;
    public BaseController(AppDbContext context)
    {
        _context = context;
    }

    protected BaseController()
    {
        throw new NotImplementedException();
    }
}