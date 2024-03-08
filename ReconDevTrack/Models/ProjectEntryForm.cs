using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Extentions;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReconDevTrack.Models
{
    public class ProjectEntryForm
    {
        [ForeignKey("AspNetUsers")]
        public string UserId { get; set; }
        public virtual ReconDevTrackUser User { get; set; }

        [ForeignKey("ShopService")]
        public Guid? ServiceId { get; set; }
        public virtual ShopService? ShopService { get; set; }

        [Key]
        public Guid ProjectId { get; set; } = Guid.NewGuid();
        //public Guid RequestId { get; set; } = Guid.NewGuid();
        public string ProjectName { get; set; } = " ";
        public string ProjectDescription { get; set; } = " ";
        public ProjectEnums.projectType ProjectType { get; set; }
        public ProjectEnums.projectPriority ProjectPriority { get; set; } = (ProjectEnums.projectPriority)3;
        public ProjectEnums.projectStatus ProjectStatus { get; set; } = (ProjectEnums.projectStatus)0;
        public string ProjectOwner { get; set; }
        public string ProjectManager { get; set; } = " ";
        public string ProjectDeveloper { get; set; } = " ";
        public string ProjectCreatedBy { get; set; } = " ";
        public string ProjectTester { get; set; } = " ";
        public DateTime ProjectCreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ProjectModifiedBy { get; set; } = DateTime.UtcNow;
        public DateTime ProjectModifiedDate { get; set; } = DateTime.UtcNow;
        public DateTime ProjectStartDate { get; set; } = DateTime.UtcNow;
        public DateTime ProjectEndDate { get; set; } = DateTime.UtcNow;
        public DateTime ProjectDueDate { get; set; } = DateTime.UtcNow;
        public string ProjectNotes { get; set; } = " ";
        public string ProjectNotesShort => ProjectNotes.Substring(0, Math.Min(ProjectNotes.Length, 10));
        public string ProjectDescriptionShort => ProjectDescription.Substring(0, Math.Min(ProjectDescription.Length, 10));

        public virtual ICollection<ProjectFile> ProjectFiles { get; set; }
        public IEnumerator GetEnumerator()
        {
            throw new NotImplementedException();
        }


    }




}
