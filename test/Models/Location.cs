
public class Location
{
    public string Name { get; set; }
    public List<string> AdvertisingSpaces { get; set; } = new List<string>();
}


public class UploadRequest
{
    public IFormFile File { get; set; }
}