namespace Service_B;

public class ServiceA(HttpClient httpClient)
{
    public async Task<bool> AskServiceAAsync()
    {
        try
        {
            var response = await httpClient.GetAsync("api/service-a");
            response.EnsureSuccessStatusCode();
            return true;
        }
        catch
        {
            return false;
        }
    }
}