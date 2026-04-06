using IceSky.WpfAnimation.Controls;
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
    /// PathFlowTestControl.xaml 的交互逻辑
    /// </summary>
    public partial class PathFlowTestControl : UserControl
    {
        public PathFlowTestControl()
        {
            InitializeComponent();
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            NativeDashAnimation.StartAnimation();
            CustomElementAnimation.StartAnimation();
        }

        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            NativeDashAnimation.PauseAnimation();
            CustomElementAnimation.PauseAnimation();
        }

        private void BtnResume_Click(object sender, RoutedEventArgs e)
        {
            NativeDashAnimation.ResumeAnimation();
            CustomElementAnimation.ResumeAnimation();
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            NativeDashAnimation.StopAnimation();
            CustomElementAnimation.StopAnimation();
        }
    }
}
