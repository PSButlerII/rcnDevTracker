
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReconDevTrack.Data;
using ReconDevTrack.Extentions;
using ReconDevTrack.Models;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReconDevTrack.Controllers
{

    public class ProjectListController : Controller
    {

        private readonly ReconDevTrackDbContext _context;
        private static Dictionary<int, TableView> TableViews = new Dictionary<int, TableView>();
        private static int NextTableViewId = 1;


        public ProjectListController(ReconDevTrackDbContext context)
        {
            _context = context;
        }

        // GET: ProjectListController
        public ActionResult Index()
        {
            return View();
        }

        // GET: ProjectListController/Details/5
        public ActionResult Details()
        {
            var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); // get logged-in userId
            var projects = _context.ProjectLists.Where(x => x.ProjectName != null && x.UserId == loggedInUserId).ToList(); // filter projects by logged-in userId

            return View(projects);
        }

        // GET: ProjectListController/Create
        [HttpPost]
        public async Task<ActionResult> IndexAsync(ProjectEntryForm ProjectLists)
        {

            var userId = ProjectLists.UserId;
            var projectId = ProjectLists.ProjectId;
            var projectname = ProjectLists.ProjectName;
            var projecttype = ProjectLists.ProjectType;
            var projectDueDate = ProjectLists.ProjectDueDate;
            var projectDescription = ProjectLists.ProjectDescription;
            var projectOwner = ProjectLists.ProjectOwner;
            _context.ProjectLists.Add(ProjectLists);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //GET: ProjectListController/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {

            var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); // get logged-in userId
            var project = await _context.ProjectLists.FirstOrDefaultAsync(x => x.ProjectId == id && x.UserId == loggedInUserId); // check if the project belongs to the logged-in user

            if (project == null)
            {
                return NotFound();
            }


            var projectEntryForm = new ProjectEntryForm
            {
                UserId = project.UserId,
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                ProjectDescription = project.ProjectDescription,
                ProjectType = project.ProjectType,
                ProjectStatus = project.ProjectStatus,
                ProjectPriority = project.ProjectPriority,
                ProjectOwner = project.ProjectOwner,
                ProjectManager = project.ProjectManager,
                ProjectCreatedBy = project.ProjectCreatedBy,
                ProjectTester = project.ProjectTester,
                ProjectCreatedDate = project.ProjectCreatedDate,
                ProjectDueDate = project.ProjectDueDate,
                ProjectModifiedBy = project.ProjectModifiedBy,
                ProjectModifiedDate = project.ProjectModifiedDate,
                ProjectStartDate = project.ProjectStartDate,
                ProjectEndDate = project.ProjectEndDate,
                ProjectNotes = project.ProjectNotes
            };
            return View(projectEntryForm);
        }

        //POST: ProjectListController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ProjectEntryForm projectEntryForm)
        {
            var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); // get logged-in userId
            var project = await _context.ProjectLists.FirstOrDefaultAsync(x => x.ProjectId == id && x.UserId == loggedInUserId); // check if the project belongs to the logged-in user
            if (project == null)
            {
                return NotFound();
            }
            _context.ProjectLists.Attach(project);

            project.ProjectName = projectEntryForm.ProjectName;
            project.ProjectDescription = projectEntryForm.ProjectDescription;
            project.ProjectType = projectEntryForm.ProjectType;
            project.ProjectStatus = projectEntryForm.ProjectStatus;
            project.ProjectPriority = projectEntryForm.ProjectPriority;
            project.ProjectOwner = projectEntryForm.ProjectOwner;
            project.ProjectManager = projectEntryForm.ProjectManager;
            project.ProjectCreatedBy = projectEntryForm.ProjectCreatedBy;
            project.ProjectTester = projectEntryForm.ProjectTester;
            project.ProjectCreatedDate = projectEntryForm.ProjectCreatedDate;
            project.ProjectDueDate = projectEntryForm.ProjectDueDate;
            project.ProjectModifiedBy = projectEntryForm.ProjectModifiedBy;
            project.ProjectModifiedDate = projectEntryForm.ProjectModifiedDate;
            project.ProjectStartDate = projectEntryForm.ProjectStartDate;
            project.ProjectEndDate = projectEntryForm.ProjectEndDate;
            project.ProjectNotes = projectEntryForm.ProjectNotes;

            _context.ProjectLists.Update(project);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details");
        }

        // GET: ProjectListController/Delete/5
        public ActionResult Delete(Guid id)
        {
            // get logged-in userId
            var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); 
            
            // check if the project belongs to the logged-in user
            var project = _context.ProjectLists.FirstOrDefault(x => x.ProjectId == id && x.UserId == loggedInUserId);

            if (project == null)
            {
                return NotFound();
            }
            
            return View(project);
        }

        // POST: ProjectListController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id, ProjectEntryForm projectEntryForm)
        {
            try
            {
                var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); // get logged-in userId
                var project = _context.ProjectLists.FirstOrDefault(x => x.ProjectId == id && x.UserId == loggedInUserId); // check if the project belongs to the logged-in user
                projectEntryForm = new ProjectEntryForm
                {
                    UserId = project.UserId,
                    ProjectId = project.ProjectId,
                    ProjectName = project.ProjectName,
                    ProjectDescription = project.ProjectDescription,
                    ProjectType = project.ProjectType,
                    ProjectStatus = project.ProjectStatus,
                    ProjectPriority = project.ProjectPriority,
                    ProjectOwner = project.ProjectOwner,
                    ProjectManager = project.ProjectManager,
                    ProjectCreatedBy = project.ProjectCreatedBy,
                    ProjectTester = project.ProjectTester,
                    ProjectCreatedDate = project.ProjectCreatedDate,
                    ProjectDueDate = project.ProjectDueDate,
                    ProjectModifiedBy = project.ProjectModifiedBy,
                    ProjectModifiedDate = project.ProjectModifiedDate,
                    ProjectStartDate = project.ProjectStartDate,
                    ProjectEndDate = project.ProjectEndDate,
                    ProjectNotes = project.ProjectNotes
                };
                _context.ProjectLists.Remove(project);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(projectEntryForm);
            }
        }

        [HttpPost]
        public IActionResult Search(string UserId, Guid ProjectId, string ProjectName, string ProjectDescription, ProjectEnums.projectType ProjectType, ProjectEnums.projectPriority ProjectPriority, ProjectEnums.projectStatus ProjectStatus, string ProjectOwner, string ProjectManager, string ProjectDeveloper, string ProjectCreatedBy, string ProjectTester, DateTime ProjectCreatedDate, DateTime ProjectModifiedBy, DateTime ProjectModifiedDate, DateTime ProjectStartDate, DateTime ProjectEndDate, DateTime ProjectDueDate, string ProjectNotes)
        {
            var projects = _context.ProjectLists
                .Where(p => (UserId == null || p.UserId == UserId) &&
                            (ProjectId == null || p.ProjectId == ProjectId) &&
                            (ProjectName == null || p.ProjectName == ProjectName) &&
                            (ProjectDescription == null || p.ProjectDescription == ProjectDescription) &&
                            (ProjectType == null || p.ProjectType == ProjectType) &&
                            (ProjectPriority == null || p.ProjectPriority == ProjectPriority) &&
                            (ProjectStatus == null || p.ProjectStatus == ProjectStatus) &&
                            (ProjectOwner == null || p.ProjectOwner == ProjectOwner) &&
                            (ProjectManager == null || p.ProjectManager == ProjectManager) &&
                            (ProjectDeveloper == null || p.ProjectDeveloper == ProjectDeveloper) &&
                            (ProjectCreatedBy == null || p.ProjectCreatedBy == ProjectCreatedBy) &&
                            (ProjectTester == null || p.ProjectTester == ProjectTester) &&
                            (ProjectCreatedDate == null || p.ProjectCreatedDate == ProjectCreatedDate) &&
                            (ProjectModifiedBy == null || p.ProjectModifiedBy == ProjectModifiedBy) &&
                            (ProjectModifiedDate == null || p.ProjectModifiedDate == ProjectModifiedDate) &&
                            (ProjectStartDate == null || p.ProjectStartDate == ProjectStartDate) &&
                            (ProjectEndDate == null || p.ProjectEndDate == ProjectEndDate) &&
                            (ProjectDueDate == null || p.ProjectDueDate == ProjectDueDate) &&
                            (ProjectNotes == null || p.ProjectNotes == ProjectNotes))
                    .ToList();
            return View(projects);
        }

        [HttpPost]
        public async Task<IActionResult> SaveColumnVisibilitySettings(Guid userId, string viewName, string columnVisibility)
        {
            var tableView = new TableView
            {
                UserId = userId,
                Name = viewName,
                ColumnVisibility = columnVisibility
            };

            _context.TableViews.Add(tableView);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteColumnVisibilitySettings(Guid userId, int viewId)
        {
            var tableView = await _context.TableViews.FindAsync(viewId);
            if (tableView != null && tableView.UserId == userId)
            {
                _context.TableViews.Remove(tableView);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetTableViews(Guid userId)
        {
            var views = await _context.TableViews.Where(v => v.UserId == userId).ToListAsync();
            Response.ContentType = "application/json";
            return Json(views);
        }

        [HttpGet]
        public async Task<IActionResult> GetTableView(Guid userId, int viewId)
        {
            var view = await _context.TableViews.FirstOrDefaultAsync(v => v.Id == viewId && v.UserId == userId);
            if (view != null)
            {
                return Json(view);
            }
            Response.ContentType = "application/json";
            return NotFound();
        }
    }
}

