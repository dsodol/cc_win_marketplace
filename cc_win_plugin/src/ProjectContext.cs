namespace CcWin;

public class ProjectContext
{
    public string ProjectDirectory { get; }

    public ProjectContext(string projectDirectory)
    {
        ProjectDirectory = Path.GetFullPath(projectDirectory);
    }

    public bool IsPathAllowed(string path, out string absolutePath)
    {
        absolutePath = Path.GetFullPath(path, ProjectDirectory);
        return absolutePath.StartsWith(ProjectDirectory + Path.DirectorySeparatorChar)
            || absolutePath == ProjectDirectory;
    }
}
