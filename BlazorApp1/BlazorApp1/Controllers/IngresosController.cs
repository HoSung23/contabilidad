using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;

namespace BlazorApp1.Controllers
{
    [ApiController]
    [Route("api/ingresos")]
    public class IngresosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IngresosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("comprobante/{id}")]
        public async Task<IActionResult> GetComprobantePdf(int id)
        {
            var ingreso = await _context.Ingresos
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingreso == null || ingreso.ComprobantePdf == null)
                return NotFound();

            // Forzar el header "inline" para mostrar el PDF en el navegador
            Response.Headers.Add("Content-Disposition", $"inline; filename=comprobante_{id}.pdf");
            return File(ingreso.ComprobantePdf, "application/pdf");
        }
    }
}
