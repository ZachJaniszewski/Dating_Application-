public class RootSettings
{
    public List<string> ApiUrls { get; set; }

    public string ActiveApiUrl => ApiUrls.Count > 0 ? ApiUrls[0] : null;
}

