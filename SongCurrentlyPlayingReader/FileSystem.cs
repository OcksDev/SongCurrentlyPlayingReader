public class FileSystem
{
    /* IMPORTANT:
     *    This is not the save system!
     * 
     * This class is made for interacting with disk files.
     * It can be used for saving player data, akin to how SaveSystem handles it, but its main purpose is for file interaction.
     * 
     * anyway, on with your coding
     */



    //change these to match your game
    public const string GameVer = "v1.0";
    public const string GameFolderName = "SongReader";
    public const string GameTrueName = "Song Reader";


    private string GameName = "?";
    public string DirectoryLol = "";
    public string OcksDirectry = "";
    public string UniversalDirectory = "";
    public string GameDirectory = "";
    public Dictionary<string, string> FileLocations = new Dictionary<string, string>();


    public void Awake2()
    {
        AssembleFilePaths();
        CreateFolder(OcksDirectry);
        CreateFolder(GameDirectory);
        CreateFolder(UniversalDirectory);

        WriteFile(FileLocations["OcksGames"], "", false);
        GameName = $"{GameTrueName} {GameVer}";
        var s = ReadFile(FileLocations["OcksGames"]);
        if (!s.Contains(GameName))
        {
            s += $"{GameName}\n";
            WriteFile(FileLocations["OcksGames"], s, true);
        }
    }
    private void Start()
    {
        //ConsoleLol.instance.ConsoleLog("Current File Location: " + DirectoryLol);
        //ConsoleLol.instance.ConsoleLog("Game Data Location: " + GameDirectory);

        //WriteFile($"{GameDirectory}\\Test.txt", "Test Data Lol", false);

        AssembleFilePaths();
    }
    public void AssembleFilePaths()
    {
        DirectoryLol = Directory.GetCurrentDirectory();
        OcksDirectry = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\Ocks";
        GameDirectory = OcksDirectry + "\\" + GameFolderName;
        UniversalDirectory = OcksDirectry + "\\Universal";

        FileLocations = new Dictionary<string, string>()
        {
            {"Output",$"{GameDirectory}\\Output.txt"},
            {"OcksGames",$"{OcksDirectry}\\Ocks_Games_Owned.txt"},
            {"OXFileTest",$"{GameDirectory}\\Testing.ox"},
        };
    }
    public void WriteFile(string FileName, string data, bool CanOverride)
    {
        //string fullpath = //Path.Combine(DirectoryLol, FileName);
        bool e = File.Exists(FileName);
        if (CanOverride || !e)
        {
            File.WriteAllText(FileName, data);
        }



        //Environment.NewLine
    }
    public string ReadFile(string FileName)
    {
        //string fullpath = Path.Combine(DirectoryLol, FileName);
        return File.ReadAllText(FileName);
    }
    public void AppendFile(string FileName, string data)
    {
        //string fullpath = Path.Combine(DirectoryLol, FileName);
        File.AppendAllText(FileName, data);
    }
    public void CreateFolder(string FolderName)
    {
        //string fullpath = Path.Combine(DirectoryLol, FolderName);
        Directory.CreateDirectory(FolderName);
    }

    public void DeleteFile(string file)
    {
        File.Delete(file);
    }

}
