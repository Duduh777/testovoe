using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/advertising")]
public class AdvertisingController : ControllerBase
{
    private readonly AdvertisingStorageService _storageService;
    private readonly ILogger<AdvertisingController> _logger;

    public AdvertisingController(
        AdvertisingStorageService storageService,
        ILogger<AdvertisingController> logger)
    {
        _storageService = storageService;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadAdvertisingData([FromForm] UploadRequest request)
    {
        if (request?.File == null || request.File.Length == 0)
        {
            return BadRequest("File is required");
        }

        try
        {
            var data = await ParseFileAsync(request.File);
            _storageService.UpdateData(data);
            return Ok("Data uploaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading advertising data");
            return StatusCode(500, "Error processing file");
        }
    }

    [HttpGet("search")]
    public IActionResult SearchAdvertisingSpaces([FromQuery] string location)
    {
        if (string.IsNullOrWhiteSpace(location))
        {
            return BadRequest("Location is required");
        }

        var spaces = _storageService.GetAdvertisingSpaces(location);
        return Ok(spaces);
    }


    private async Task<Dictionary<string, List<string>>> ParseFileAsync(IFormFile file)
    {
        var result = new Dictionary<string, List<string>>();

        using var stream = new StreamReader(file.OpenReadStream());
        while (!stream.EndOfStream)
        {
            var line = await stream.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) continue;

            var adSpace = parts[0].Trim();
            var locations = parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(l => l.Trim())
                                .Where(l => !string.IsNullOrEmpty(l))
                                .ToList();

            foreach (var location in locations)
            {
                if (!result.ContainsKey(location))
                {
                    result[location] = new List<string>();
                }
                result[location].Add(adSpace);
            }
        }

        return result;
    }
}