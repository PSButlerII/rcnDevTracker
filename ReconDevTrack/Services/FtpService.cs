using FluentFTP;
using Microsoft.Extensions.Options;
using System.Net;

namespace ReconDevTrack.Services
{
    public class FtpService : IDisposable
    {
        private readonly FtpSettings _ftpSettings;
        private FtpClient _client;

        public FtpService(IOptions<FtpSettings> ftpSettings)
        {
            _ftpSettings = ftpSettings.Value;
        }

        private FtpClient GetClient()
        {
            if (_client == null || !_client.IsConnected)
            {
                _client = new FtpClient(_ftpSettings.Host, new NetworkCredential(_ftpSettings.Username, _ftpSettings.Password));
                _client.Connect();
            }

            return _client;
        }

        public void UploadFile(Stream stream, string remotePath)
        {
            var client = GetClient();
            client.UploadStream(stream, remotePath, FtpRemoteExists.Overwrite, createRemoteDir: true);
        }

        // Other FTP methods like DownloadFile, DeleteFile, etc.

        public void Dispose()
        {
            _client?.Disconnect();
            _client?.Dispose();
        }
    }
}
