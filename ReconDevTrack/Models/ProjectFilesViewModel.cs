namespace ReconDevTrack.Models
{
    public class ProjectFilesViewModel
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string FolderName { get; set; }
        public List<ProjectFile> Files { get; set; }
    }
}
