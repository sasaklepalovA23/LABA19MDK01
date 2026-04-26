using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LABA19MDK01
{
    public partial class KaryselTovarovWindow : Window
    {
        public KaryselTovarovWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PathGeometry carouselPath = this.FindResource("CarouselPath") as PathGeometry;
            if (carouselPath == null)
            {
                MessageBox.Show("Не удалось найти ресурс CarouselPath!");
                return;
            }
            CarouselAnimationHelper.SetCarouselPath(carouselPath);

            List<Image> products = new List<Image> { Product1, Product2, Product3, Product4, Product5 };
            TimeSpan totalDuration = TimeSpan.FromSeconds(20);
            TimeSpan individualDelay = TimeSpan.FromSeconds(totalDuration.TotalSeconds / products.Count);

            for (int i = 0; i < products.Count; i++)
            {
                Image currentProduct = products[i];

                DoubleAnimation progressAnimation = new DoubleAnimation
                {
                    From = 0.0,
                    To = 1.0,
                    Duration = totalDuration,
                    RepeatBehavior = RepeatBehavior.Forever,
                    AutoReverse = false,
                    BeginTime = TimeSpan.FromSeconds(individualDelay.TotalSeconds * i)
                };

                Storyboard storyboard = new Storyboard();
                storyboard.Children.Add(progressAnimation);

                Storyboard.SetTarget(progressAnimation, currentProduct);
                Storyboard.SetTargetProperty(progressAnimation, new PropertyPath(CarouselAnimationHelper.ProgressProperty));

                storyboard.Begin(this);
            }
        }
    }
}
