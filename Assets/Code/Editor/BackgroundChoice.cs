namespace DetectiveDave.EditorTools
{
    public static class BackgroundChoice
    {
        const string PlaceholderPrefix = "placeholder_";
        const string PreviousSetupName = "new_york_skyline_moody";

        public static bool ShouldReplace(string currentSpriteName) =>
            string.IsNullOrEmpty(currentSpriteName)
            || currentSpriteName.StartsWith(PlaceholderPrefix)
            || currentSpriteName == PreviousSetupName;
    }
}
