using Android.Content;
using Android.Provider;
using AndroidUri = Android.Net.Uri;

namespace Numbers_Mobile
{
    internal static class AndroidStorage
    {
        public static string SaveDirectory =>
            Path.Combine(Android.OS.Environment.ExternalStorageDirectory!.AbsolutePath, "R&C", "Numbers");

        public static async Task<bool> EnsureAccessAsync()
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(30))
            {
                // Android 11+: "All files access" is granted in Settings, not via a runtime dialog.
                if (Android.OS.Environment.IsExternalStorageManager) return true;

                Context context = (Context?)Platform.CurrentActivity ?? Android.App.Application.Context;
                Intent intent = new(Settings.ActionManageAppAllFilesAccessPermission,
                    AndroidUri.Parse($"package:{context.PackageName}"));
                intent.AddFlags(ActivityFlags.NewTask);
                context.StartActivity(intent);
                return false; // The user grants it, then saves again.
            }

            PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<Permissions.StorageWrite>();
            return status == PermissionStatus.Granted;
        }
    }
}
