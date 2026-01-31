using FornecedorService.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class FornecedorController : ControllerBase
{
    private readonly FornecedorDbContext _db;

    public FornecedorController(FornecedorDbContext db)
    {
        _db = db;
    }

    [HttpGet("idPorRazaoSocial")]
    public async Task<IActionResult> GetIdPorRazaoSocial([FromQuery] string idPorRazaoSocial)
    {
        var fornecedor = await _db.Fornecedores
            .FirstOrDefaultAsync(f => f.RazaoSocial == idPorRazaoSocial);

        if (fornecedor == null)
            return NotFound();

        return Ok(fornecedor.FornecedorId);
    }
}
