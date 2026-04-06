using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace IceSky.WpfAnimation.Sample.Controls
{
    /// <summary>
    /// ParticleTestControl.xaml 的交互逻辑
    /// </summary>
    public partial class ParticleTestControl : UserControl
    {
        public ParticleTestControl()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                double centerX = particleHost.ActualWidth / 2;
                double centerY = particleHost.ActualHeight / 2;
                txtRotateCenterX.Text = centerX.ToString();
                txtRotateCenterY.Text = centerY.ToString();

            };
            cbDark.Checked += (o, e) => { grdBg.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333")); cbDark.Foreground = Brushes.WhiteSmoke; };
            cbDark.Unchecked += (o, e) => { grdBg.Background = Brushes.White; cbDark.Foreground = Brushes.Black; };
            cbParticleTemplate.SelectionChanged += (s, e) =>
            {
                switch ((cbParticleTemplate.SelectedItem as ComboBoxItem).Content.ToString())
                {
                    case "默认形状":
                        particleHost.ParticleTemplate = null;
                        break;
                    case "渐变圆形":
                        particleHost.ParticleTemplate = (DataTemplate)Resources["CircleParticleTemplate"];
                        break;
                    case "文字":
                        particleHost.ParticleTemplate = (DataTemplate)Resources["TextParticleTemplate"];
                        break;
                    case "星形":
                        particleHost.ParticleTemplate = (DataTemplate)Resources["StarParticleTemplate"];
                        break;
                }
            };
            cbContourPath.SelectionChanged += (s, e) =>
            {
                switch ((cbContourPath.SelectedItem as ComboBoxItem).Content.ToString())
                {
                    case "无":
                        particleHost.ContourPath = null;
                        break;
                    case "心形":
                        // 缩放并居中心形路径
                        var heartGeo = (Geometry)Resources["HeartGeometry"];
                        var heartGeoCopy = heartGeo.Clone();
                        var transformGroup = new TransformGroup();
                        transformGroup.Children.Add(new ScaleTransform(2, 2, 100, 60));
                        transformGroup.Children.Add(new TranslateTransform(
                            (particleHost.ActualWidth / 2),
                            (particleHost.ActualHeight / 2)));
                        heartGeoCopy.Transform = transformGroup;
                        particleHost.ContourPath = heartGeoCopy;
                        break;
                    case "五角星":
                        var starGeo = (Geometry)Resources["StarGeometry"];
                        var starGeoCopy = starGeo.Clone();
                        var starTransform = new TransformGroup();
                        starTransform.Children.Add(new ScaleTransform(1.5, 1.5, 100, 90));
                        starTransform.Children.Add(new TranslateTransform(
                            (particleHost.ActualWidth / 2),
                            (particleHost.ActualHeight / 2)));
                        starGeoCopy.Transform = starTransform;
                        particleHost.ContourPath = starGeoCopy;
                        break;
                }
            };
            btnReset.Click += (o, e) =>
            {
                chkAutoAnimation.IsChecked = true;
                txtParticleCount.Text = "200";
                cbParticleTemplate.SelectedIndex = 0;
                cbShape.SelectedIndex = 0;
                cbContourPath.SelectedIndex = 0;
                txtDuration.Text = "3";
                txtMinSize.Text = "2";
                txtMaxSize.Text = "8";
                chkInfiniteLoop.IsChecked = true;
                tbPColor.Text = "#FF4A90E2";
                tbPColor1.Text = "#FFE24AFF";
                txtMinOpacity.Text = "0.5";
                txtMinOpacity.Text = "1";
                txtScaleStart.Text = "1";
                txtScaleEnd.Text = "0.1";
                txtScaleSpeed.Text = "1";
                txtXJitterRange.Text = "0";
                txtYJitterRange.Text = "0";
                txtJitterSpeed.Text = "1";
                txtInnerRange.Text = "20";
                txtOuterRange.Text = "200";
                cbHorizontalAlignment.SelectedIndex = 1;
                cbVerticalAlignment.SelectedIndex = 1;
                txtSpawnOffsetX.Text = "0";
                txtSpawnOffsetY.Text = "0";
                chkFixedRotateCenter.IsChecked = false;
                txtRotateSpeed.Text = "0";
                cbSpawnPosition.SelectedIndex = 0;
                txtLineLength.Text = "100";
                txtLineAngle.Text = "0";
                chkCollision.IsChecked = false;
                cbMoveDirection.SelectedIndex = 0;
                txtMoveSpeedMin.Text = "1.0";
                txtMoveSpeedMax.Text = "4.0";
                txtSpecifiedAngle.Text = "0";
                txtAnimationDistance.Text = "0";
                txtRotateAngularSpeed.Text = "0";
                cbRotateDirection.SelectedIndex = 0;
                chkContinuous.IsChecked = false;
            };
        }

        private void CbMoveDirection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (panPosition != null)
                panPosition.Visibility = cbMoveDirection.SelectedIndex > 3 ? Visibility.Visible : Visibility.Collapsed;
            if (panDistance != null)
                panDistance.Visibility = cbMoveDirection.SelectedIndex != 3 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            particleHost.StartAnimation();
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            particleHost.StopAnimation();
        }

    }
}
