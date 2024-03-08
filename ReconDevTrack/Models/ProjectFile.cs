using ReconDevTrack.Extentions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReconDevTrack.Models
{
    public class ProjectFile
    {
        [Key]
        public string Id { get; set; } = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        public string FileName { get; set; }
        public string UniqueFileName { get; set; }
        public string UploadFilePath { get; set; }
        public string DownloadFilePath { get; set; }
        public string FolderName { get; set; }
        public ProjectEnums.FileExtension FileExtension { get; set; }
        public string RemotePath { get; set; }


        [ForeignKey("ProjectEntryForm")]
        public Guid ProjectId { get; set; }
        public virtual ProjectEntryForm ProjEntForm { get; set; }
        public string ProjectName { get; internal set; }

        //public class ProjectEntryForm
        //{
        //    // Other properties go here

        //    public List<ProjectFile> Files { get; internal set; }
        //}
    }

}
