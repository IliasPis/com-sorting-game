using System;
using System.Threading.Tasks;

namespace ExerciseEngine.Saving
{
    /// <summary>
    /// Saves the screen as a picture on the computer of the player, without an account and without a server. A second
    /// click while a picture is being prepared has no effect.
    /// </summary>
    public sealed class ReportSaver
    {
        private readonly ICamera _camera;
        private readonly IBrowser _browser;
        private bool _isBusy;

        public ReportSaver(ICamera camera, IBrowser browser)
        {
            _camera = camera;
            _browser = browser;
        }

        /// <returns>False when another picture is still being prepared.</returns>
        public async Task<bool> SaveAsync(string playerName)
        {
            if (_isBusy)
            {
                return false;
            }

            _isBusy = true;

            try
            {
                byte[] picture = await _camera.TakePictureAsync();
                string fileName = SafeFileName.From(playerName, fallback: "report", ".png");
                _browser.Download(fileName, "image/png", Convert.ToBase64String(picture));
                return true;
            }
            finally
            {
                // Also after an error, or the button would stay without effect until the game is reloaded.
                _isBusy = false;
            }
        }
    }
}
