using DetectiveDave.EditorTools;
using NUnit.Framework;

namespace DetectiveDave.Tests
{
    public class BackgroundChoiceTests
    {
        [Test]
        public void An_empty_background_is_replaced()
        {
            Assert.IsTrue(BackgroundChoice.ShouldReplace(null));
            Assert.IsTrue(BackgroundChoice.ShouldReplace(""));
        }

        [Test]
        public void A_placeholder_background_is_replaced()
        {
            Assert.IsTrue(BackgroundChoice.ShouldReplace("placeholder_background"));
        }

        [Test]
        public void The_skyline_the_setup_installed_before_is_replaced()
        {
            Assert.IsTrue(BackgroundChoice.ShouldReplace("new_york_skyline_moody"));
        }

        [Test]
        public void The_current_skyline_stays()
        {
            Assert.IsFalse(BackgroundChoice.ShouldReplace("keyboard_skyline_green_glow"));
        }

        [Test]
        public void A_picture_the_user_chose_stays()
        {
            Assert.IsFalse(BackgroundChoice.ShouldReplace("my_own_sky"));
        }
    }
}
