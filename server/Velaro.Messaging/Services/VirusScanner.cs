using System;
using System.IO;
using System.Threading.Tasks;
using Velaro.Messaging.Lib.Clam;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface IVirusScanner
    {
        Task<AntiVirusResult> ScanAsync(Stream stream);
    }

    public class VirusScanner : IVirusScanner
    {
        private static readonly ILoggingService Logger = new LoggingService<VirusScanner>();
        
        public async Task<AntiVirusResult> ScanAsync(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var server = AppSettings.AntiVirusServer;

            if (server == null)
            {
                Logger.Warn("No antivirus server configured");
                return AntiVirusResult.Unknown;
            }
            
            Logger.Info($"Scanning stream with {server}");
            
            var clam = new ClamClient(server);
            var scanResult = await clam.SendAndScanFileAsync(stream).ConfigureAwait(false);
            stream.Seek(0, SeekOrigin.Begin);

            switch (scanResult.Result)
            {
                case ClamScanResults.Clean:
                    Logger.Info("Stream is clean");
                    return AntiVirusResult.Clean;
                case ClamScanResults.VirusDetected:
                    Logger.Info("Stream is infected");
                    return AntiVirusResult.VirusDetected;
                case ClamScanResults.Error:
                    Logger.Info("Error scanning stream");
                    return AntiVirusResult.Error;
                case ClamScanResults.Unknown:
                    Logger.Info("Unknown scan result");
                    return AntiVirusResult.Unknown;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public enum AntiVirusResult
    {
        Clean,
        VirusDetected,
        Error,
        Unknown
    }
}
