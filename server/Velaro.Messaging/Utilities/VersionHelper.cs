#nullable disable

using System.IO;
using System.Reflection;

namespace Velaro.Messaging.Utilities
{
    public static class VersionHelper
    {
        public static string GetAssemblyVersion()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fileInfo = new FileInfo(assembly.Location);
            var lastWriteTime = fileInfo.LastWriteTime;
            return $"{lastWriteTime.Year}.{lastWriteTime.Month}.{lastWriteTime.Day}.{lastWriteTime.Second}";
        }
    }
}
