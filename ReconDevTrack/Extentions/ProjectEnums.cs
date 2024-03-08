using System.ComponentModel.DataAnnotations;

namespace ReconDevTrack.Extentions
{
    /// <summary>
    /// 
    /// </summary>
    public class ProjectEnums
    {
        public enum projectType
        {
            /// <summary>
            /// The project is a new development
            /// </summary>
            [Display(Name = "New Development")]
            NewDevelopment,

            /// <summary>
            /// The project is a new feature
            /// </summary>
            [Display(Name = "Enhancement")]
            Enhancement,

            /// <summary>
            /// The project is a bug fix
            /// </summary>
            [Display(Name = "Bug Fix")]
            BugFix,

            /// <summary>
            /// The project is for finding new information.
            /// </summary>
            [Display(Name = "Research")]
            Research,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Other")]
            Other,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Personal")]
            Personal,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Training")]
            Training,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Maintenance")]
            Maintenance,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Support")]
            Support,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Documentation")]
            Documentation,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Testing")]
            Testing,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Fabrication")]
            Fabrication,

            /// <summary>
            /// 
            /// </summary>
            [Display(Name = "Prototype")]
            Prototype

        }
        public enum projectPriority
        {
            [Display(Name = "critical")]
            Critical,

            [Display(Name = "major")]
            Major,

            [Display(Name = "medium")]
            Medium,

            [Display(Name = "minor")]
            Minor
        }
        public enum projectStatus
        {
            [Display(Name = "new")]
            New,

            [Display(Name = "in progress")]
            InProgress,

            [Display(Name = "on hold")]
            OnHold,

            [Display(Name = "completed")]
            Completed,

            [Display(Name = "cancelled")]
            Cancelled
        }
        public enum RoomType
        {
            General,
            Private,
            Public,
            Secret,
            Support,
            Admin,
            Moderator,
            User,
            Guest,
            All,
            None
        }
        public enum LocationType
        {
            [Display(Name = "Online")]
            ConferenceRoom,
            [Display(Name = "Training Site")]
            TrainingRoom,
            [Display(Name = "Office")]
            Office,
            [Display(Name = "Other")]
            Other
        }

        public enum ServiceType
        {
            [Display(Name = "Research Services")]
            ResearchServices,
            [Display(Name = "Development Services")]
            DevelopmentServices,
            [Display(Name = "Testing Services")]
            TestingServices,
            [Display(Name = "Training Services")]
            TrainingServices,
            [Display(Name = "Innovation and Design")]
            InnovationAndDesign,
            [Display(Name = "Fabrication Services")]
            FabricationServices,
            [Display(Name = "Consulting and Advisory Services")]
            ConsultingAndAdvisoryServices,
            [Display(Name = "Analytical Services")]
            AnalyticalServices,
        }


        public enum FileExtension
        {
            [Display(Name = ".txt")]
            Txt,
            [Display(Name = ".doc")]
            Doc,
            [Display(Name = ".docx")]
            Docx,
            [Display(Name = ".xls")]
            Xls,
            [Display(Name = ".xlsx")]
            Xlsx,
            [Display(Name = ".ppt")]
            Ppt,
            [Display(Name = ".pptx")]
            Pptx,
            [Display(Name = ".pdf")]
            Pdf,
            [Display(Name = ".jpg")]
            Jpg,
            [Display(Name = ".png")]
            Png,
            [Display(Name = ".gif")]
            Gif,
            [Display(Name = ".csv")]
            Csv,
            [Display(Name = ".xml")]
            Xml,
            [Display(Name = ".html")]
            Html,
            [Display(Name = ".css")]
            Css,
            [Display(Name = ".js")]
            Js,
            [Display(Name = ".json")]
            Json,
            [Display(Name = ".mp3")]
            Mp3,
            [Display(Name = ".mp4")]
            Mp4,
            [Display(Name = ".avi")]
            Avi,
            [Display(Name = ".mkv")]
            Mkv,
            [Display(Name = ".zip")]
            Zip,
            [Display(Name = ".rar")]
            Rar
        }


    }

    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum value)
        {
            var fieldInfo = value.GetType().GetField(value.ToString());

            var descriptionAttributes = fieldInfo.GetCustomAttributes(
                typeof(DisplayAttribute), false) as DisplayAttribute[];

            if (descriptionAttributes == null) return string.Empty;
            return (descriptionAttributes.Length > 0) ? descriptionAttributes[0].Name : value.ToString();
        }
    }

}
