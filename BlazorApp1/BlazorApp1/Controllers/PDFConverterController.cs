using Aspose.Pdf;
using Aspose.Pdf.XfaConverter;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PDFConverterController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("(Nombre de archivo)");

        using var pdfStream = file.OpenReadStream();
        using var memoryStream = new MemoryStream();

        // Cargar el PDF con Aspose.PDF
        var pdfDocument = new Document(pdfStream);

        // Guardar como Excel
        var saveOptions = new ExcelSaveOptions();
        pdfDocument.Save(memoryStream, saveOptions);

        memoryStream.Position = 0;
        return File(memoryStream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "archivo.xlsx");
    }
}
