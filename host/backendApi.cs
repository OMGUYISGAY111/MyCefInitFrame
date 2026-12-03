/// <summary>
/// 后端api
/// </summary>
public class BackendBridge
{
    public string GetVersion()
    {
        return "1.0.0";
    }

    public async Task<string> readFile(string path)
    {
        await Task.Delay(100);
        return $"hi: {path}";        
    }
}