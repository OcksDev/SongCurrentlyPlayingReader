using Windows.Media.Control;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("a v2");
        var f = new FileSystem();
        // AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        Console.WriteLine("b");
        f.Awake2();
        Console.WriteLine("c");
        f.WriteFile(f.FileLocations["Output"], "-", true);
        Console.WriteLine("d");

        // Start the thing method and await its completion
        await thing(f);
    }

    public static int att;
    public static string old = "";

    public static async Task thing(FileSystem f)
    {
        CancellationTokenSource cts = new CancellationTokenSource();
        GlobalSystemMediaTransportControlsSessionManager manager = null;

        try
        {
            manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error requesting session: {ex.Message}");
            Console.ReadLine();
        }

        while (!cts.Token.IsCancellationRequested)
        {
            var session = manager?.GetCurrentSession();
            if (session == null)
            {
                att++;
                Console.Clear();
                Console.WriteLine($"No active media session. (x{att})");
                f.WriteFile(f.FileLocations["Output"], "-", true);
                await Task.Delay(250, cts.Token);  // Delay with cancellation support
                continue;
            }

            var mediaProperties = await session.TryGetMediaPropertiesAsync();

            att = 0;
            if (old == mediaProperties.Title)
            {
                await Task.Delay(1000, cts.Token);
                continue;
            }
            old = mediaProperties.Title;
            Console.Clear();
            Console.WriteLine($"Title v2:  {mediaProperties.Title}");
            Console.WriteLine($"Artist: {mediaProperties.Artist}");
            f.WriteFile(f.FileLocations["Output"], $"{mediaProperties.Title}\n{mediaProperties.Artist}", true);
            // App that owns the session (Chrome, Spotify, etc.)
            // Console.WriteLine($"Source App: {session.SourceAppUserModelId}");
            await Task.Delay(500, cts.Token); // Delay with cancellation support
        }
    }
}