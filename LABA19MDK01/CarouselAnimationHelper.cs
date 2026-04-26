using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LABA19MDK01
{
    public static class CarouselAnimationHelper
    {
        private static PathGeometry _carouselPath;

        public static void SetCarouselPath(PathGeometry path)
        {
            _carouselPath = path;
        }

        public static readonly DependencyProperty ProgressProperty =
            DependencyProperty.RegisterAttached(
                "Progress",
                typeof(double),
                typeof(CarouselAnimationHelper),
                new PropertyMetadata(0.0, OnProgressChanged));

        public static double GetProgress(DependencyObject obj)
        {
            return (double)obj.GetValue(ProgressProperty);
        }

        public static void SetProgress(DependencyObject obj, double value)
        {
            obj.SetValue(ProgressProperty, value);
        }

        private static void OnProgressChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Image image = d as Image;
            if (image == null) return;

            double progress = (double)e.NewValue;
            if (_carouselPath == null) return;

            Point point;
            Point tangent;
            _carouselPath.GetPointAtFractionLength(progress, out point, out tangent);
            Canvas.SetLeft(image, point.X - image.Width / 2);
            Canvas.SetTop(image, point.Y - image.Height / 2);
            const double minYOnPath = 50;
            const double maxYOnPath = 350;
            double normalizedY = Math.Max(0, Math.Min(1, (point.Y - minYOnPath) / (maxYOnPath - minYOnPath)));
            const double minOpacity = 0.2;
            const double maxOpacity = 1.0;
            image.Opacity = minOpacity + (maxOpacity - minOpacity) * normalizedY;
            const double minScale = 0.5;
            const double maxScale = 1.2;
            double currentScale = minScale + (maxScale - minScale) * normalizedY;

            if (image.RenderTransform is ScaleTransform scaleTransform)
            {
                scaleTransform.ScaleX = currentScale;
                scaleTransform.ScaleY = currentScale;
            }
        }
    }
}
