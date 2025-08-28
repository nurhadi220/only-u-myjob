using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

[ApiController]
[Route("api/weight")]
public class ScannerController : ControllerBase
{
    [HttpPost("data")]
    [Produces("application/json")]
    public IActionResult ReceiveData([FromBody] ScannerData data)
    {
        Console.WriteLine($"[SCANNER] RawData: {data.Raw}");
        return Ok(new { message = "Data diterima", raw = data.Raw });
    }
}
