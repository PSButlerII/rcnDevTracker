using FluentFTP;
using FluentFTP.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Evaluation;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ReconDevTrack.Data;
using ReconDevTrack.Extentions;
using ReconDevTrack.Helpers;
using ReconDevTrack.Models;
using ReconDevTrack.Services;
using Serilog;
using System.Net;
using System.Text.RegularExpressions;

namespace ReconDevTrack.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ProjectFilesController : Controller
    {
        private readonly ReconDevTrackDbContext _context;
        private readonly ReconLogger _logger;
        private readonly FtpSettings _ftpSettings;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <param name="storageClient"></param>
        public ProjectFilesController(ReconDevTrackDbContext context, ReconLogger logger, IOptions<FtpSettings> ftpSettings)
        {
            _context = context;
            _logger = logger;
            _ftpSettings = ftpSettings.Value;
            //ConfigureLogging();
        }


        public IActionResult Files(Guid id)
        {
            
            var project = _context.ProjectLists.FirstOrDefault(p => p.ProjectId == id);

            if (project == null)
            {
                return NotFound();
            }

            var files = _context.ProjectFiles.Where(f => f.ProjectId == id).ToList();

            var model = new ProjectFilesViewModel
            {
                ProjectId = id,
                Files = files,
                ProjectName = project.ProjectName
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult UploadFile(IFormFile file, Guid projectId, string projectName)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("File not selected.");
                }

                var host = EncryptionHelper.Decrypt(_ftpSettings.Host);
                var username = EncryptionHelper.Decrypt(_ftpSettings.Username);
                var password = EncryptionHelper.Decrypt(_ftpSettings.Password);
                var newTruncGuid= Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                var uniqueId =  Regex.Replace(newTruncGuid, @"[^a-zA-Z0-9]", "");
                var downloadFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                var fileName = $"{uniqueId}-" + Path.GetFileName(file.FileName);
                var localPath = Path.GetTempPath();
                var projectDirectory = $"projectfiles/Uploads/{projectId}/";
                var remotePath = $"{projectDirectory}{fileName}";
                _logger.Log($"File name: {fileName}");
                int port = 21;

                using (var sftpClient = new FtpClient(host, username, password, port, null, null))
                {
                    sftpClient.Connect();
                    if (!sftpClient.DirectoryExists(projectDirectory))
                    {
                        sftpClient.CreateDirectory(projectDirectory);
                    }
                    using (var stream = file.OpenReadStream())
                    {
                        // log the contents of the stream
                        _logger.Log($"Stream contents: {stream.ToString}");
                        // create the directory if it doesn't exist                        
                        sftpClient.UploadStream(stream, remotePath, FtpRemoteExists.Overwrite, true);
                        // log the file upload json
                        _logger.Log($"File uploaded: {remotePath}");
                    }

                    sftpClient.Disconnect();
                }

                // Save the file metadata to the database.
                var projectFile = new ProjectFile
                {
                    FileName = file.FileName,
                    UniqueFileName = fileName,
                    RemotePath = remotePath,
                    ProjectId = projectId,
                    FolderName = localPath,
                    UploadFilePath = remotePath,
                    DownloadFilePath = downloadFilePath,
                    ProjectName = projectName,
                };

                _context.ProjectFiles.Add(projectFile);
                _context.SaveChanges();

                return RedirectToAction("Files", new { id = projectId });
            }
            // catch ssh exception
            catch (Renci.SshNet.Common.SshConnectionException ex)
            {
                _logger.LogError(ex);
                return BadRequest(ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                return BadRequest(ex);
            }
        }

        public IActionResult DownloadFile(string remotePath, string fileName)
        {
            try
            {
                using var client = new FtpClient(EncryptionHelper.Decrypt(_ftpSettings.Host), new NetworkCredential(EncryptionHelper.Decrypt(_ftpSettings.Username), EncryptionHelper.Decrypt(_ftpSettings.Password)));
                client.Connect();

                //var fileName = Path.GetFileName(remotePath);
                var tempFilePath = Path.GetTempFileName();
                
                client.DownloadFile(tempFilePath, remotePath);

                var fileStream = new FileStream(tempFilePath, FileMode.Open, FileAccess.Read);
                return new FileStreamResult(fileStream, "application/octet-stream") { FileDownloadName = fileName };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                return BadRequest(ex.Message);
            }
        }

        // GET: ProjectFiles/Delete/5
        public async Task<IActionResult> Delete(string fileId, Guid projectId)
        {
            if (fileId == null)
            {
                return NotFound();
            }

            var projectFile = await _context.ProjectFiles
                .FirstOrDefaultAsync(m => m.Id == fileId);
            if (projectFile == null)
            {
                return NotFound();
            }

            var viewModel = new ProjectFile
            {
                ProjectId = projectId,
                FileName = projectFile.FileName,
                Id = fileId
            };

            return View(viewModel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(Guid projectId,string fileId)
        {
            try
            {
                using var client = new FtpClient(EncryptionHelper.Decrypt(_ftpSettings.Host), new NetworkCredential(EncryptionHelper.Decrypt(_ftpSettings.Username), EncryptionHelper.Decrypt(_ftpSettings.Password)));
                client.Connect();
                System.Diagnostics.Debug.WriteLine($"Project ID: {projectId}, File ID: {fileId}");
                var remotePath = _context.ProjectFiles.FirstOrDefault(f => f.Id == fileId).RemotePath;
                var filename = _context.ProjectFiles.FirstOrDefault(f => f.Id == fileId).UniqueFileName;
                var workingdirectory = "h:/root/home/rcndev-001/www";
                var filepath = $"/{remotePath}{filename}";
                Console.WriteLine($"Working directory: {workingdirectory}");
                // Delete the file from the FTP server
                bool what = client.FileExists($"/projectfiles");
                string[] listylist = client.GetNameListing();
                Console.WriteLine($"File exists: {what}");
                Console.WriteLine($"File list: {listylist}");

                client.DeleteFile(filepath);
                // Remove the file metadata from the database
                var projectFile = await _context.ProjectFiles.FindAsync(fileId);
                if (projectFile != null)
                {
                    _context.ProjectFiles.Remove(projectFile);
                    _context.SaveChanges();
                }

                return RedirectToAction("Files", new { id = projectId });
            }
            catch (Renci.SshNet.Common.SshConnectionException ex)
            {
                _logger.LogError(ex);
                return BadRequest(ex);
            }
            catch(FileNotFoundException ex)
            {
                _logger.LogError(ex);
                _logger.Log($"File not found:Removing from database. \r\n{ex.Message}");
                var projectFile = await _context.ProjectFiles.FindAsync(fileId);
                if (projectFile != null)
                {
                    _context.ProjectFiles.Remove(projectFile);
                    _context.SaveChanges();
                }

                return RedirectToAction("Files", new { id = projectId });
            }
            catch(FtpCommandException ex)
            {
                _logger.LogError(ex);
                _logger.Log($"FTP Command Exception: Removing from database. \r\n{ex.Message}");
                var projectFile = await _context.ProjectFiles.FindAsync(fileId);
                if (projectFile != null)
                {
                    _context.ProjectFiles.Remove(projectFile);
                    _context.SaveChanges();
                }

                return RedirectToAction("Files", new { id = projectId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                return BadRequest(ex);
            }
        }

        #region "Document Editor"
        public IActionResult OpenDocumentEditor(Guid id)
        {
            var files = GetProjectFiles(id);

            if (files == null)
            {
                return NotFound();
            }

            var model = new ProjectFilesViewModel()
            {
                Files = files,
                ProjectId = _context.ProjectLists.FirstOrDefault(p => p.ProjectId == id).ProjectId,
                ProjectName = _context.ProjectLists.FirstOrDefault(p => p.ProjectId == id)?.ProjectName
            };

            return View(model);
        }

        public List<ProjectFile> GetProjectFiles(Guid id)
        {
            var project = _context.ProjectLists.FirstOrDefault(p => p.ProjectId == id);

            if (project == null)
            {
                return null;
            }

            var files = _context.ProjectFiles.Where(f => f.ProjectId == id).ToList();

            return files;
        }

        [HttpGet("api/file/{projectId}/{filename}")]
        public async Task<IActionResult> GetFileContent(Guid projectId, string filename)
        {
            var projectFile = _context.ProjectFiles.FirstOrDefault(f => f.ProjectId == projectId && f.FileName == filename);
            if (projectFile == null)
            {
                _logger.LogError($"File '{filename}' not found in project with id {projectId}.");
                return NotFound();
            }

            var remotePath = projectFile.RemotePath;
            var mimeType = MimeMappingHelper.GetMimeType(Path.GetExtension(filename));

            try
            {
                using var client = new FtpClient(EncryptionHelper.Decrypt(_ftpSettings.Host), new NetworkCredential(EncryptionHelper.Decrypt(_ftpSettings.Username), EncryptionHelper.Decrypt(_ftpSettings.Password)));
                client.Connect();

                var tempFilePath = Path.GetTempFileName();
                client.DownloadFile(tempFilePath, remotePath);

                // Return the file content as the response
                var fileStream = new FileStream(tempFilePath, FileMode.Open, FileAccess.Read);
                return new FileStreamResult(fileStream, mimeType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error downloading file {filename} for project {projectId}. Message: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error downloading file");
            }
        }
     

        [HttpPost("api/file/save")]
        public async Task<IActionResult> SaveOrUpdateFile(Guid projectId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File not selected.");
            }

            var host = EncryptionHelper.Decrypt(_ftpSettings.Host);
            var username = EncryptionHelper.Decrypt(_ftpSettings.Username);
            var password = EncryptionHelper.Decrypt(_ftpSettings.Password);
            var uniqueId = Guid.NewGuid().ToString();
            var downloadFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            var fileName = $"{uniqueId}" + Path.GetFileName(file.FileName);
            var localPath = Path.GetTempPath();
            var remotePath = $"Uploads/";

            int port = 21;

            try
            {
                using (var sftpClient = new FtpClient(host, username, password, port, null, null))
                {
                    sftpClient.Connect();

                    using (var stream = file.OpenReadStream())
                    {
                        sftpClient.UploadStream(stream, remotePath, FtpRemoteExists.Overwrite, true);
                    }

                    sftpClient.Disconnect();
                }

                var projectFile = _context.ProjectFiles.FirstOrDefault(f => f.ProjectId == projectId && f.FileName == file.FileName);

                if (projectFile == null)
                {
                    projectFile = new ProjectFile
                    {
                        FileName = file.FileName,
                        RemotePath = remotePath,
                        ProjectId = projectId,
                        FolderName = localPath,
                        UploadFilePath = remotePath,
                        DownloadFilePath = downloadFilePath,
                        ProjectName = _context.ProjectLists.FirstOrDefault(p => p.ProjectId == projectId)?.ProjectName,
                    };
                    _context.ProjectFiles.Add(projectFile);
                }
                else
                {
                    projectFile.FileName = file.FileName;
                    projectFile.RemotePath = remotePath;
                    projectFile.FolderName = localPath;
                    projectFile.UploadFilePath = remotePath;
                    projectFile.DownloadFilePath = downloadFilePath;
                }

                await _context.SaveChangesAsync();

                return Ok(new { message = "File saved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                return BadRequest(ex);
            }
        }

        //[HttpGet("api/file/{projectId}/{filename}")]
        //public IActionResult GetFileContent(Guid projectId, string filename)
        //{
        //    var projectFile = _context.ProjectFiles.FirstOrDefault(f => f.ProjectId == projectId && f.FileName == filename);
        //    if (projectFile == null)
        //    {
        //        _logger.LogError($"File '{filename}' not found in project with id {projectId}.");
        //        return NotFound();
        //    }

        //    var remotePath = projectFile.RemotePath;

        //    try
        //    {
        //        using var client = new FtpClient(EncryptionHelper.Decrypt(_ftpSettings.Host), new NetworkCredential(EncryptionHelper.Decrypt(_ftpSettings.Username), EncryptionHelper.Decrypt(_ftpSettings.Password)));
        //        client.Connect();

        //        var tempFilePath = Path.GetTempFileName();
        //        client.DownloadFile(tempFilePath, remotePath);

        //        // Read the file content into a byte array
        //        byte[] fileContent = System.IO.File.ReadAllBytes(tempFilePath);

        //        // Determine the file type based on the file extension
        //        string fileType = Path.GetExtension(filename).ToLower();

        //        // Return the file content as the response
        //        return File(fileContent, fileType);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"Error downloading file {filename} for project {projectId}. Message: {ex.Message}");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Error downloading file");
        //    }
        //}

        //[HttpPost("api/file/save")]
        //public async Task<IActionResult> SaveOrUpdateFile(Guid projectId, IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //    {
        //        return BadRequest("File not selected.");
        //    }

        //    var host = EncryptionHelper.Decrypt(_ftpSettings.Host);
        //    var username = EncryptionHelper.Decrypt(_ftpSettings.Username);
        //    var password = EncryptionHelper.Decrypt(_ftpSettings.Password);
        //    var uniqueId = Guid.NewGuid().ToString();
        //    var downloadFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        //    var fileName = $"{uniqueId}" + Path.GetFileName(file.FileName);
        //    var localPath = Path.GetTempPath();
        //    var remotePath = $"Uploads/";

        //    int port = 21;

        //    try
        //    {
        //        using (var sftpClient = new FtpClient(host, username, password, port, null, null))
        //        {
        //            sftpClient.Connect();

        //            using (var stream = file.OpenReadStream())
        //            {
        //                _logger.Log($"Stream contents: {stream.ToString}");
        //                sftpClient.UploadStream(stream, remotePath, FtpRemoteExists.Overwrite, true);
        //                _logger.Log($"File uploaded: {remotePath}");
        //            }

        //            sftpClient.Disconnect();
        //        }

        //        var projectFile = _context.ProjectFiles.FirstOrDefault(f => f.ProjectId == projectId && f.FileName == file.FileName);

        //        if (projectFile == null)
        //        {
        //            projectFile = new ProjectFile
        //            {
        //                FileName = file.FileName,
        //                RemotePath = remotePath,
        //                ProjectId = projectId,
        //                FolderName = localPath,
        //                UploadFilePath = remotePath,
        //                DownloadFilePath = downloadFilePath,
        //                ProjectName = _context.ProjectLists.FirstOrDefault(p => p.ProjectId == projectId)?.ProjectName,
        //            };
        //            _context.ProjectFiles.Add(projectFile);
        //        }
        //        else
        //        {
        //            projectFile.FileName = file.FileName;
        //            projectFile.RemotePath = remotePath;
        //            projectFile.FolderName = localPath;
        //            projectFile.UploadFilePath = remotePath;
        //            projectFile.DownloadFilePath = downloadFilePath;
        //        }

        //        await _context.SaveChangesAsync();

        //        return Ok(new { message = "File saved successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex);
        //        return BadRequest(ex);
        //    }
        //}
        #endregion

        /*private static void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .WriteTo.File(
                    Path.Combine("Logs", "Project-files.log"),
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level}] {Message}{NewLine}{Exception}")
                .CreateLogger();
        }*/

    }
}

