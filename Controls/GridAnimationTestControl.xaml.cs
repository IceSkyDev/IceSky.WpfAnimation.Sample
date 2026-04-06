using IceSky.WpfAnimation.GridAnimations;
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
    /// GridAnimationTestControl.xaml 的交互逻辑
    /// </summary>
    public partial class GridAnimationTestControl : UserControl
    {
        private GridAnimation animation;
        private PerspectiveWaveAnimation _perspectiveAnim;
        public GridAnimationTestControl()
        {
            InitializeComponent();
            setCenter();
            chkCusCenter.Checked += (o, e) => setCenter();
            chkCusCenter.Unchecked += (o, e) => setCenter();
            void setCenter()
            {
                sldCenterX.Value = sldColCount.Value / 2;
                sldCenterY.Value = sldRowCount.Value / 2;
            }
        }

        private void StartAnimation_Click(object sender, RoutedEventArgs e)
        {
            var duration = sldDuration.Value;
            var tab = tabAni.SelectedItem as TabItem;
            if (tab != null)
                animation = tab.Tag switch
                {
                    "CircleWave" => new CircleWaveAnimation
                    {
                        WaveSpeed = sldWaveSpeed.Value,
                        WaveAmplitude = sldWaveHeight.Value,
                    },
                    "Shockwave" => new ShockwaveAnimation
                    {
                        WaveWidth = (int)sldWaveWidth.Value,
                    },
                    "PerspectiveWave" => new PerspectiveWaveAnimation
                    {
                        WaveSpeed = sldPWaveSpeed.Value,
                        PerspectiveIntensity = perspectiveSlider.Value,
                        Amplitude = sldPWaveHeight.Value,
                    },
                    "SineWave" => new SineWaveAnimation
                    {
                        WaveSpacing = sldWaveSpace.Value,
                        RowOffsetDistance = sldWaveOffset.Value,
                        VerticalAmplitude = sldSWaveHeight.Value,
                    },
                    "ScanLine" => new ScanLineAnimation
                    {
                        ScanLineCount = (int)sldScanLineCount.Value,
                        ScanLineWidth = sldScanLineWidth.Value,
                        IsCrossScan = cbCross.IsChecked == true,
                        RotateAngle = sldRotateAngle.Value,
                    },
                    "PolygonPulse" => new PolygonPulseAnimation
                    {
                        PolygonType = (PolygonType)Enum.Parse(typeof(PolygonType), (cbPolygonType.SelectedItem as ComboBoxItem).Tag.ToString()),
                        PulseCount = (int)sldPulseCount.Value,
                        PulseWidth = sldPulseWidth.Value,
                        IsRotatePulse = cbRotatePulse.IsChecked == true,
                        IsAlternateRotateDir = cbAlternateRotate.IsChecked == true,
                    },
                    "SpiralRotate" => new SpiralRotateAnimation
                    {
                        SpiralCount = (int)sldSpiralCount.Value,
                        SpiralWidth = sldSpiralWidth.Value,
                        SpiralSpacing = sldSpiralSpacing.Value,
                        CenterRadius = sldCenterRadius.Value,
                        Clockwise = cbClockwise.IsChecked == true,
                    },
                    "RadiationRay" => new RadiationRayAnimation
                    {
                        RayCount = (int)sldRayCount.Value,
                        RayWidth = sldRayWidth.Value,
                        DashSpacing = sldDashSpacing.Value,
                        RotateSpeed = sldRotateSpeed.Value,
                        Outside = cbOutside.IsChecked == true,
                    },
                };
            animation.Duration = duration;
            animation.MinScale = sldMinScale.Value;
            animation.MaxScale = sldMaxScale.Value;
            animation.MinOpacity = sldMinOpacity.Value;
            animation.ItemRotateSpeed = (int)sldItemRotateSpeed.Value;
            gridControl.StartAnimation(animation);
        }
        private void StopAnimation_Click(object sender, RoutedEventArgs e)
        {
            gridControl.StopAnimation();
        }

        // 新增暂停按钮点击事件（XAML中需添加对应按钮）
        private void PauseAnimation_Click(object sender, RoutedEventArgs e)
        {
            gridControl.PauseAnimation();
        }

        // 新增继续按钮点击事件（XAML中需添加对应按钮）
        private void ResumeAnimation_Click(object sender, RoutedEventArgs e)
        {
            gridControl.ResumeAnimation();
        }
    }
}
