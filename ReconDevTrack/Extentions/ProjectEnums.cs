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

        public enum FileCategory
        {
            [Display(Name = "Document")]
            Document,
            [Display(Name = "Spreadsheet")]
            Spreadsheet,
            [Display(Name = "Presentation")]
            Presentation,
            [Display(Name = "Image")]
            Image,
            [Display(Name = "Audio")]
            Audio,
            [Display(Name = "Video")]
            Video,
            [Display(Name = "Archive")]
            Archive,
            [Display(Name = "Code")]
            Code,
            [Display(Name = "Data")]
            Data,
            [Display(Name = "Other")]
            Other
        }   

        public enum FileSize
        {
            [Display(Name = "B")]
            B,
            [Display(Name = "KB")]
            KB,
            [Display(Name = "MB")]
            MB,
            [Display(Name = "GB")]
            GB,
            [Display(Name = "TB")]
            TB
        }

        public enum LoggerType
        {
            [Display(Name = "File")]
            File,
            [Display(Name = "Database")]
            Database,
            [Display(Name = "Console")]
            Console,
            [Display(Name = "Trace")]
            Trace,
            [Display(Name = "Event Log")]
            EventLog,
            [Display(Name = "Email")]
            Email,
            [Display(Name = "Chat")]
            Chat,
            [Display(Name = "Web Service")]
            WebService,
            [Display(Name = "API")]
            API,
        }

        public enum LogLevel
        {
            [Display(Name = "Trace")]
            Trace,
            [Display(Name = "Debug")]
            Debug,
            [Display(Name = "Information")]
            Information,
            [Display(Name = "Warning")]
            Warning,
            [Display(Name = "Error")]
            Error,
            [Display(Name = "Critical")]
            Critical,
            [Display(Name = "None")]
            None
        }

        public enum LogCategory
        {
            [Display(Name = "General")]
            General,
            [Display(Name = "Security")]
            Security,
            [Display(Name = "Database")]
            Database,
            [Display(Name = "File")]
            File,
            [Display(Name = "Network")]
            Network,
            [Display(Name = "Web")]
            Web,
            [Display(Name = "API")]
            API,
            [Display(Name = "Service")]
            Service,
            [Display(Name = "Application")]
            Application,
            [Display(Name = "System")]
            System,
            [Display(Name = "User")]
            User,
            [Display(Name = "Admin")]
            Admin,
            [Display(Name = "Developer")]
            Developer,
            [Display(Name = "Tester")]
            Tester,
            [Display(Name = "Support")]
            Support,
            [Display(Name = "Training")]
            Training,
            [Display(Name = "Documentation")]
            Documentation,
            [Display(Name = "Testing")]
            Testing,
            [Display(Name = "Fabrication")]
            Fabrication,
            [Display(Name = "Prototype")]
            Prototype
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
