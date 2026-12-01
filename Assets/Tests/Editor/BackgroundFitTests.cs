using DetectiveDave.LevelPlay;
using DetectiveDave.Levels;
using DetectiveDave.PlayerPlay;
using NUnit.Framework;
using UnityEngine;

namespace DetectiveDave.Tests
{
    public class BackgroundFitTests
    {
        static readonly Vector2 View = new Vector2(16f, 9f);
        static readonly Vector2 Portrait = new Vector2(1.41f, 2.118f);
        static readonly ScreenRect ViewRect = ScreenRect.Around(Vector2.zero, View * 0.5f);

        [System.Serializable]
        sealed class PlacementData
        {
            public bool visible = true;
            public Vector2 offset;
            public float zoom;
        }

        static BackgroundPlacement Placement(Vector2 offset, float zoom)
        {
            var placement = new BackgroundPlacement();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new PlacementData { offset = offset, zoom = zoom }), placement);
            return placement;
        }

        [Test]
        public void ThePictureCoversTheCoverageAtZoomOne()
        {
            var fit = BackgroundFit.Of(Portrait, ViewRect, View, new BackgroundPlacement());
            Assert.AreEqual(View.x / Portrait.x, fit.Scale, 0.001f);
        }

        [Test]
        public void NoOffsetKeepsThePictureCentredOnTheCoverage()
        {
            var coverage = ScreenRect.Around(new Vector2(3f, -2f), View * 0.5f);
            var fit = BackgroundFit.Of(Portrait, coverage, View, new BackgroundPlacement());
            Assert.AreEqual(new Vector2(3f, -2f), fit.Center);
        }

        [Test]
        public void ZoomMakesThePictureLarger()
        {
            var fit = BackgroundFit.Of(Portrait, ViewRect, View, Placement(Vector2.zero, 2f));
            Assert.AreEqual(2f * View.x / Portrait.x, fit.Scale, 0.001f);
        }

        [Test]
        public void TheOffsetNeverShowsAnEdge()
        {
            var fit = BackgroundFit.Of(Portrait, ViewRect, View, Placement(new Vector2(1f, 1f), 1f));
            Assert.AreEqual(0f, fit.Center.x, 0.001f);
            var spareHeight = Portrait.y * fit.Scale - View.y;
            Assert.AreEqual(spareHeight * 0.5f, fit.Center.y, 0.001f);
        }

        [Test]
        public void ASmallOffsetMovesByThatShareOfTheReferenceView()
        {
            var fit = BackgroundFit.Of(Portrait, ViewRect, View, Placement(new Vector2(0f, 0.1f), 1f));
            Assert.AreEqual(0.9f, fit.Center.y, 0.001f);
        }

        [Test]
        public void TheReferenceViewAndNotTheCoverageSetsTheOffsetDistance()
        {
            var wideCoverage = ScreenRect.Around(Vector2.zero, View);
            var fit = BackgroundFit.Of(Portrait, wideCoverage, View, Placement(new Vector2(0f, 0.1f), 1f));
            Assert.AreEqual(0.9f, fit.Center.y, 0.001f);
        }

        [Test]
        public void ThePictureStillCoversAWideCoverageAroundAPortraitPicture()
        {
            var wideCoverage = ScreenRect.Around(Vector2.zero, new Vector2(30f, 8f));
            var fit = BackgroundFit.Of(Portrait, wideCoverage, View, new BackgroundPlacement());
            Assert.GreaterOrEqual(Portrait.x * fit.Scale, wideCoverage.Size.x - 0.001f);
            Assert.GreaterOrEqual(Portrait.y * fit.Scale, wideCoverage.Size.y - 0.001f);
        }

        [Test]
        public void ThePictureCoversATallCoverageAroundAWidePicture()
        {
            var widePicture = new Vector2(4f, 1f);
            var tallCoverage = ScreenRect.Around(Vector2.zero, new Vector2(5f, 12f));
            var fit = BackgroundFit.Of(widePicture, tallCoverage, View, new BackgroundPlacement());
            Assert.AreEqual(tallCoverage.Size.y / widePicture.y, fit.Scale, 0.001f);
            Assert.GreaterOrEqual(widePicture.x * fit.Scale, tallCoverage.Size.x);
        }

        [Test]
        public void AnOffsetBeyondTheSpareRoomStopsAtTheCoverageEdge()
        {
            var fit = BackgroundFit.Of(Portrait, ViewRect, View, Placement(new Vector2(5f, -5f), 1f));
            var spare = Portrait * fit.Scale - View;
            Assert.AreEqual(0f, fit.Center.x, 0.001f);
            Assert.AreEqual(-spare.y * 0.5f, fit.Center.y, 0.001f);
        }

        [Test]
        public void MirroringDoesNotMoveTheCentreOfTheDrawnPicture()
        {
            var boundsCenter = new Vector2(0.3f, -0.2f);
            var wanted = new Vector2(2f, 1f);
            var plain = BackgroundFit.PivotPosition(wanted, boundsCenter, false, false, 4f);
            var mirrored = BackgroundFit.PivotPosition(wanted, boundsCenter, true, true, 4f);
            Assert.AreEqual(wanted, plain + boundsCenter * 4f);
            Assert.AreEqual(wanted, mirrored + new Vector2(-boundsCenter.x, -boundsCenter.y) * 4f);
        }

        [Test]
        public void ACentredPictureHasItsPivotOnTheWantedCentre()
        {
            Assert.AreEqual(new Vector2(2f, 1f), BackgroundFit.PivotPosition(new Vector2(2f, 1f), Vector2.zero, true, false, 3f));
        }

        [Test]
        public void ANewPlacementIsVisibleAndNotFlipped()
        {
            var placement = new BackgroundPlacement();
            Assert.IsTrue(placement.Visible);
            Assert.IsFalse(placement.FlipX);
            Assert.IsFalse(placement.FlipY);
            Assert.AreEqual(1f, placement.Zoom);
        }

        static readonly Vector2 Landscape = new Vector2(19.2f, 10.8f);

        static float VisibleWidthShare(Vector2 spriteSize, ScreenRect coverage)
        {
            var fit = BackgroundFit.Of(spriteSize, coverage, coverage.Size, new BackgroundPlacement());
            return Mathf.Min(1f, coverage.Size.x / (spriteSize.x * fit.Scale));
        }

        static float VisibleHeightShare(Vector2 spriteSize, ScreenRect coverage)
        {
            var fit = BackgroundFit.Of(spriteSize, coverage, coverage.Size, new BackgroundPlacement());
            return Mathf.Min(1f, coverage.Size.y / (spriteSize.y * fit.Scale));
        }

        [Test]
        public void ALandscapePictureOnASixteenByNineViewIsSeenWhole()
        {
            Assert.AreEqual(1f, VisibleWidthShare(Landscape, ViewRect), 0.001f);
            Assert.AreEqual(1f, VisibleHeightShare(Landscape, ViewRect), 0.001f);
        }

        [Test]
        public void ALandscapePictureOnASixteenByTenViewShowsAllHeightAndNineTenthsOfTheWidth()
        {
            var view = ScreenRect.Around(Vector2.zero, new Vector2(8f, 5f));
            Assert.AreEqual(1f, VisibleHeightShare(Landscape, view), 0.001f);
            Assert.AreEqual(0.9f, VisibleWidthShare(Landscape, view), 0.001f);
        }

        [Test]
        public void TheZoomedViewIsStillCoveredWithoutAGap()
        {
            var zoomed = ScreenRect.Around(new Vector2(7f, 3f), View * 0.5f * 0.35f);
            var fit = BackgroundFit.Of(Landscape, zoomed, zoomed.Size, new BackgroundPlacement());
            Assert.GreaterOrEqual(Landscape.x * fit.Scale, zoomed.Size.x - 0.001f);
            Assert.GreaterOrEqual(Landscape.y * fit.Scale, zoomed.Size.y - 0.001f);
        }

        [Test]
        public void TheWorldCoverageOfAWideBoardShowsOnlyAFractionOfALandscapePictureAtRest()
        {
            var board = ScreenRect.Around(Vector2.zero, new Vector2(8f, 8f / 3f));
            var coverage = BackgroundCoverage.Zooming(Vector2.zero, 4.5f, 16f / 9f, board, 0.35f, 0.05f);
            var home = ScreenRect.Around(Vector2.zero, View * 0.5f);
            var fit = BackgroundFit.Of(Landscape, coverage, home.Size, new BackgroundPlacement());
            var share = home.Size.x / (Landscape.x * fit.Scale);
            Assert.AreEqual(0.67f, share, 0.01f);
        }
    }
}
