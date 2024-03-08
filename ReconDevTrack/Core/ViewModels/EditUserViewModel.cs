using Microsoft.AspNetCore.Mvc.Rendering;
using ReconDevTrack.Areas.Identity.Data;

namespace ReconDevTrack.Core.ViewModels
{
    public class EditUserViewModel
    {
        public ReconDevTrackUser User { get; set; }

        public IList<SelectListItem> Roles { get; set; }
    }
}
