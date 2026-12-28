using System.Threading.Tasks;

namespace ExerciseEngine.Saving
{
    /// <summary>Takes a picture of the screen. In a game this happens at the end of a frame.</summary>
    public interface ICamera
    {
        /// <returns>The bytes of a PNG file.</returns>
        Task<byte[]> TakePictureAsync();
    }
}
