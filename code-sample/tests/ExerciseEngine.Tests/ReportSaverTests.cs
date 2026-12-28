using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExerciseEngine.Saving;
using NUnit.Framework;

namespace ExerciseEngine.Tests
{
    public class ReportSaverTests
    {
        private readonly Browser _browser = new Browser();
        private readonly Camera _camera = new Camera();

        [SetUp]
        public void Clear_the_downloads()
        {
            _browser.Downloads.Clear();
        }

        [Test]
        public async Task The_picture_arrives_unchanged_and_with_a_safe_name()
        {
            var saver = new ReportSaver(_camera, _browser);

            Task<bool> saving = saver.SaveAsync("Anna / 4b");
            _camera.Finish(new byte[] { 137, 80, 78, 71 });

            Assert.That(await saving, Is.True);
            Assert.That(_browser.Downloads, Has.Count.EqualTo(1));
            Assert.That(_browser.Downloads[0].FileName, Is.EqualTo("Anna-4b.png"));
            Assert.That(Convert.FromBase64String(_browser.Downloads[0].Base64), Is.EqualTo(new byte[] { 137, 80, 78, 71 }));
        }

        [Test]
        public async Task A_second_click_has_no_effect_while_a_picture_is_being_prepared()
        {
            var saver = new ReportSaver(_camera, _browser);

            Task<bool> first = saver.SaveAsync("Anna");
            Assert.That(await saver.SaveAsync("Anna"), Is.False);

            _camera.Finish(Array.Empty<byte>());
            await first;
            Assert.That(_browser.Downloads, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task After_an_error_the_player_can_try_again()
        {
            var saver = new ReportSaver(_camera, _browser);

            Task<bool> first = saver.SaveAsync("Anna");
            _camera.Fail();
            Assert.That(async () => await first, Throws.InvalidOperationException);

            Task<bool> second = saver.SaveAsync("Anna");
            _camera.Finish(Array.Empty<byte>());
            Assert.That(await second, Is.True);
        }

        private sealed class Camera : ICamera
        {
            private TaskCompletionSource<byte[]> _picture = new TaskCompletionSource<byte[]>();

            public Task<byte[]> TakePictureAsync()
            {
                _picture = new TaskCompletionSource<byte[]>();
                return _picture.Task;
            }

            public void Finish(byte[] picture)
            {
                _picture.SetResult(picture);
            }

            public void Fail()
            {
                _picture.SetException(new InvalidOperationException("The screen could not be read."));
            }
        }

        private sealed class Browser : IBrowser
        {
            public List<(string FileName, string Base64)> Downloads { get; } = new List<(string, string)>();

            public void Download(string fileName, string mediaType, string base64)
            {
                Downloads.Add((fileName, base64));
            }
        }
    }
}
