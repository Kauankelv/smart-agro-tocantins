[ApiController]
[Route("api/[controller]")]
public class SensorController : ControllerBase
{
    private static List<SensorData> _data = new List<SensorData>();

    [HttpPost]
    public IActionResult Post([FromBody] SensorData data)
    {
        data.Timestamp = DateTime.Now;
        _data.Add(data);
        return Ok("Dados recebidos!");
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_data);
    }
}