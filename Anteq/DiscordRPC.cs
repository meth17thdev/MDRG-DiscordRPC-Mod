using DiscordRPC;

namespace DiscordRPCMod.Anteq;

public class DiscordRPC : IDisposable
{
    private const string ApplicationID = "1503155575972823125";
    
    public DiscordRpcClient Client { get; init; }
    
    public static DiscordRPC Instance { get; private set; }

    public DiscordRPC()
    {
        Client = new DiscordRpcClient(ApplicationID);
        Client.Initialize();
        Instance = this;
    }

    public void SetPresence()
    {
        
    }

    public void Dispose()
    {
        Client?.Dispose();
        GC.SuppressFinalize(this);
    }
}