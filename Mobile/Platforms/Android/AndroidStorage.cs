namespace Numbers_Mobile
{
	internal static class AndroidStorage
	{
		public static string SaveDirectory =>
			Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDocuments)!.AbsolutePath, "R&C", "Numbers");

		public static async Task<bool> EnsureAccessAsync()
		{
			// Android 11+: an app can create its own files in Documents without any permission.
			if (OperatingSystem.IsAndroidVersionAtLeast(30)) return true;

			PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
			if (status != PermissionStatus.Granted)
				status = await Permissions.RequestAsync<Permissions.StorageWrite>();
			return status == PermissionStatus.Granted;
		}
	}
}
