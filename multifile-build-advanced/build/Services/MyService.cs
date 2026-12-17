public class MyService : IMyService
{
    public string GetVersion()
    {
        InstallTool("dotnet:https://api.nuget.org/v3/index.json?package=GitVersion.Tool&version=7.0.2");
        var version = GitVersion();
        return version.FullSemVer;
    }
}
