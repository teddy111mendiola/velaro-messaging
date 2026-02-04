namespace Velaro.Messaging.Utilities
{
    public static class CacheBuster
    {
        private static string _versionNumber;

        public static string GetVersionNumber()
        {
            if (_versionNumber != null) return _versionNumber;
            _versionNumber = VersionHelper.GetAssemblyVersion();
            return _versionNumber;
        }
    }
}