using IceSky.WpfAnimation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IceSky.WpfAnimation.Sample.Controls
{
    /// <summary>
    /// CommonAnimationTestControl.xaml 的交互逻辑
    /// </summary>
    public partial class CommonAnimationTestControl : UserControl
    {
        public CommonAnimationTestControl()
        {
            InitializeComponent();
        }
        private void PlayAnimation(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var anis = FindResource(btn.CommandParameter) as AnimationCollection;
            var fe = btn.Tag as FrameworkElement ?? tbMain;
            fe.StopAnimations(true);
            var t0 = anis.Settings.FirstOrDefault(s => s.TargetProperty.Equals("opacity", StringComparison.OrdinalIgnoreCase));
            if (t0 is null)
                fe.Opacity = 1;
            else fe.Opacity = (double)t0.FromValue;
            if (anis != null)
                AnimatedElement.SetAnimations(fe, anis);
            fe.PlayAnimations();
        }

        private void BtnClick_AnimationCompleted(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("动画播放完成！");
        }

        private void BtnControl_Play(object sender, RoutedEventArgs e)
        {
            btnHover.PlayAnimations();
        }

        private void BtnControl_Pause(object sender, RoutedEventArgs e)
        {
            btnHover.PauseAnimations();
        }

        private void BtnControl_Resume(object sender, RoutedEventArgs e)
        {
            btnHover.ResumeAnimations();
        }

        private void BtnControl_Stop(object sender, RoutedEventArgs e)
        {
            btnHover.StopAnimations();
        }
    }
}
