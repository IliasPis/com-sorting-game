using ExerciseEngine.Saving;
using NUnit.Framework;

namespace ExerciseEngine.Tests
{
    public class SafeFileNameTests
    {
        [TestCase("Μαρία", "Μαρία.png")]
        [TestCase("Anna  Lind", "Anna-Lind.png")]
        [TestCase("  Zoë!  ", "Zoë.png")]
        [TestCase("Class 4b / table 2", "Class-4b-table-2.png")]
        [TestCase("🎻 Ada", "Ada.png")]
        public void A_name_keeps_its_letters_and_numbers(string typed, string expected)
        {
            Assert.That(SafeFileName.From(typed, "report", ".png"), Is.EqualTo(expected));
        }

        [TestCase("../../secret", "secret.png")]
        [TestCase(@"C:\Windows\system.ini", "C-Windows-system-ini.png")]
        [TestCase("name\0.exe", "name-exe.png")]
        [TestCase("line\r\nbreak", "line-break.png")]
        public void A_path_or_a_control_character_never_reaches_the_file_system(string typed, string expected)
        {
            Assert.That(SafeFileName.From(typed, "report", ".png"), Is.EqualTo(expected));
        }

        [TestCase("")]
        [TestCase("...")]
        [TestCase("CON", Description = "Reserved on Windows")]
        [TestCase("lpt1", Description = "Reserved on Windows")]
        public void Without_a_usable_name_the_fallback_is_used(string typed)
        {
            Assert.That(SafeFileName.From(typed, "report", ".png"), Is.EqualTo("report.png"));
        }

        [Test]
        public void A_very_long_name_is_shortened()
        {
            Assert.That(SafeFileName.From(new string('a', 500), "report", ".png"), Has.Length.EqualTo(64));
        }

        [Test]
        public void Half_a_character_is_left_out()
        {
            string half = "🎻"[..1];

            Assert.That(SafeFileName.From($"Ada{half}", "report", ".png"), Is.EqualTo("Ada.png"));
        }

        [Test]
        public void Two_ways_to_write_an_accent_give_the_same_name()
        {
            Assert.That(
                SafeFileName.From("Jose\u0301", "report", ".png"),
                Is.EqualTo(SafeFileName.From("Jos\u00e9", "report", ".png")));
        }
    }
}
