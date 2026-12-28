namespace ExerciseEngine.Saving
{
    /// <summary>The web page around the game. Only text can cross this border, so the picture travels as Base64.</summary>
    public interface IBrowser
    {
        void Download(string fileName, string mediaType, string base64);
    }
}
