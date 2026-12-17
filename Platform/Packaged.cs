using System.Runtime.InteropServices;

namespace pxdWatermark.Platform;

/// <summary>
/// Whether this copy runs as an MSIX package (the Microsoft Store build). The zip build from GitHub never is. Store
/// rules differ: no self-update, start-up through a StartupTask, no downloading code (so no Chatterbox), and the
/// install folder is locked.
/// </summary>
public static class Packaged
{
    private const int AppModelErrorNoPackage = 15700;
    private const int ErrorInsufficientBuffer = 122;

    private static readonly Lazy<bool> Is = new(Check);

    public static bool IsPackaged => Is.Value;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, char[]? packageFullName);

    private static bool Check()
    {
        if (Environment.GetEnvironmentVariable("PXDWM_FAKE_PACKAGED") == "1")
            return true;   // self-test renders of the Store look
        if (!OperatingSystem.IsWindowsVersionAtLeast(8))
            return false;
        try
        {
            var length = 0;
            var rc = GetCurrentPackageFullName(ref length, null);
            return rc != AppModelErrorNoPackage && (rc == ErrorInsufficientBuffer || rc == 0);
        }
        catch
        {
            return false;
        }
    }
}
