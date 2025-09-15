namespace AI_Console.Foundation;

record ApplicationConfiguration
{
    public string Endpoint { get; set; } = "https://eastus.api.cognitive.microsoft.com/";
    public string DeploymentName { get; set; } = "gpt-35-turbo";
    public string ApiKey { get; set; } = "aa6ac262afb6414684394437c409be96";
    public string ModelId { get; set; } = "gpt-35-turbo";
}

