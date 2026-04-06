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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IceSky.WpfAnimation.Sample.Controls
{
    /// <summary>
    /// ShapeTestControl.xaml 的交互逻辑
    /// </summary>
    public partial class ShapeTestControl : UserControl
    {
        private List<ShapeItem> ShapeItems = [new ShapeItem { Name="矩形",Data="M0,0 L100,0 L100,100 L0,100 Z" },
            new ShapeItem {Name="圆形",Data="M50,0 A50,50 0 1 0 50,100 A50,50 0 1 0 50,0 Z" }, new ShapeItem {Name="三角形",Data="M50,0 L100,100 L0,100 Z" },
            new ShapeItem {Name="菱形",Data="M50,0 L100,50 L50,100 L0,50 Z" }, new ShapeItem {Name="六边形",Data="M50,0 L90,25 L90,75 L50,100 L10,75 L10,25 Z" },
            new ShapeItem { Name="五角星",Data="M50,0 L61,35 L98,35 L68,57 L79,91 L50,70 L21,91 L32,57 L2,35 L39,35 Z"}, new ShapeItem { Name="心形",Data="M50,30 C20,10 0,50 50,90 C100,50 80,10 50,30 Z"},
            new ShapeItem {Name="圆角矩形",Data="M20,0 L80,0 A20,20 0 0 1 100,20 L100,80 A20,20 0 0 1 80,100 L20,100 A20,20 0 0 1 0,80 L0,20 A20,20 0 0 1 20,0 Z" },
            new ShapeItem {Name="椭圆",Data="M10,50 C10,30 30,10 50,10 C70,10 90,30 90,50 C90,70 70,90 50,90 C30,90 10,70 10,50 Z" },
            new ShapeItem {Name="六边形变体",Data="M50,10 L90,30 L90,70 L50,90 L10,70 L10,30 Z" },
            new ShapeItem {Name="六边形变体2",Data="M30,20 L70,20 L90,50 L70,80 L30,80 L10,50 Z" },];
        private List<ShapeItem> allShapes = new List<ShapeItem>
            {
                // ==================== 基础形状 ====================
                new ShapeItem { Name="矩形", Data="M0,0 L100,0 L100,60 L0,60 Z" },
                new ShapeItem { Name="正方形", Data="M10,10 L90,10 L90,90 L10,90 Z" },
                new ShapeItem { Name="圆形", Data="M50,0 A50,50 0 1 0 50,100 A50,50 0 1 0 50,0 Z" },
                new ShapeItem { Name="椭圆", Data="M50,0 A50,30 0 1 0 50,60 A50,30 0 1 0 50,0 Z" },
                new ShapeItem { Name="三角形", Data="M50,0 L100,100 L0,100 Z" },
                new ShapeItem { Name="倒三角形", Data="M0,0 L100,0 L50,100 Z" },
                new ShapeItem { Name="菱形", Data="M50,0 L100,50 L50,100 L0,50 Z" },
                new ShapeItem { Name="平行四边形", Data="M20,0 L100,0 L80,100 L0,100 Z" },
                new ShapeItem { Name="梯形", Data="M20,0 L80,0 L100,100 L0,100 Z" },
                new ShapeItem { Name="五边形", Data="M50,0 L95,35 L77,91 L23,91 L5,35 Z" },
                new ShapeItem { Name="六边形", Data="M50,0 L90,25 L90,75 L50,100 L10,75 L10,25 Z" },
                new ShapeItem { Name="六边形1",Data="M50,10 L90,30 L90,70 L50,90 L10,70 L10,30 Z" },
                new ShapeItem { Name="六边形2",Data="M30,20 L70,20 L90,50 L70,80 L30,80 L10,50 Z" },
                new ShapeItem { Name="八边形", Data="M30,0 L70,0 L100,30 L100,70 L70,100 L30,100 L0,70 L0,30 Z" },
                new ShapeItem { Name="十字形", Data="M30,0 L70,0 L70,30 L100,30 L100,70 L70,70 L70,100 L30,100 L30,70 L0,70 L0,30 L30,30 Z" },
                new ShapeItem { Name="X形", Data="M0,0 L40,0 L50,10 L60,0 L100,0 L60,40 L70,50 L60,60 L100,100 L60,100 L50,90 L40,100 L0,100 L40,60 L30,50 L40,40 Z" },

                // ==================== 星形和多角形 ====================
                new ShapeItem { Name="五角星", Data="M50,0 L63,35 L100,35 L71,55 L82,90 L50,70 L18,90 L29,55 L0,35 L37,35 Z" },
                new ShapeItem { Name="六角星", Data="M50,0 L59,12 L75,12 L66,25 L75,37 L59,37 L50,50 L41,37 L25,37 L34,25 L25,12 L41,12 Z" },
                new ShapeItem { Name="小圆角矩形", Data="M10,0 L90,0 A10,10 0 0 1 100,10 L100,90 A10,10 0 0 1 90,100 L10,100 A10,10 0 0 1 0,90 L0,10 A10,10 0 0 1 10,0 Z" },
                new ShapeItem { Name="大圆角矩形", Data="M30,0 L70,0 A30,30 0 0 1 100,30 L100,70 A30,30 0 0 1 70,100 L30,100 A30,30 0 0 1 0,70 L0,30 A30,30 0 0 1 30,0 Z" },

                // ==================== 心形和有机形状 ====================
                new ShapeItem { Name="心形", Data="M50,30 C20,10 0,50 50,90 C100,50 80,10 50,30 Z" },
                new ShapeItem { Name="叶子", Data="M50,0 C80,30 80,70 50,100 C20,70 20,30 50,0 Z" },
                new ShapeItem { Name="鱼形", Data="M20,50 C0,30 0,70 20,50 L60,20 L100,30 L90,50 L100,70 L60,80 Z" },
                new ShapeItem { Name="云朵", Data="M20,50 C0,40 10,20 30,20 C40,5 60,5 70,20 C90,20 100,40 80,50 C100,60 90,80 70,80 C60,95 40,95 30,80 C10,80 0,60 20,50 Z" },
                new ShapeItem { Name="花朵", Data="M50,0 C60,20 80,20 70,40 C90,40 90,60 70,60 C80,80 60,80 50,60 C40,80 20,80 30,60 C10,60 10,40 30,40 C20,20 40,20 50,0 Z" },

                // ==================== 箭头和指示符 ====================
                new ShapeItem { Name="右箭头", Data="M0,30 L50,30 L50,0 L100,50 L50,100 L50,70 L0,70 Z" },
                new ShapeItem { Name="左箭头", Data="M50,0 L50,30 L100,30 L100,70 L50,70 L50,100 L0,50 Z" },
                new ShapeItem { Name="上箭头", Data="M30,50 L30,100 L70,100 L70,50 L100,50 L50,0 L0,50 Z" },
                new ShapeItem { Name="下箭头", Data="M30,0 L30,50 L0,50 L50,100 L100,50 L70,50 L70,0 Z" },
                new ShapeItem { Name="双向箭头", Data="M30,20 L50,0 L70,20 L60,20 L60,80 L70,80 L50,100 L30,80 L40,80 L40,20 Z" },
                new ShapeItem { Name="箭头标签", Data="M20,20 L80,20 L80,0 L100,50 L80,100 L80,80 L20,80 L20,100 L0,50 L20,0 L20,20 Z" },
            };


        public ShapeTestControl()
        {
            InitializeComponent();
            InitializeEvents();
        }
        private void InitializeEvents()
        {
            Loaded += MainWindow_Loaded;
            cbFromData.SelectionChanged += (o, e) => txtStartPathData.Text = cbFromData.SelectedValue.ToString();
            cbToData.SelectionChanged += (o, e) => txtEndPathData.Text = cbToData.SelectedValue.ToString();
            cbEaseMode.SelectionChanged += (o, e) =>
            {
                var en = (cbEaseMode.SelectedItem as ComboBoxItem).Content.ToString();
                var ease = FindResource(en) as IEasingFunction;
                gmcTest.EasingFunction = ease;
            };
            btnStartAni.Click += (o, e) => { gmcTest.StartMorphAnimation(); };
            btnStopAni.Click += (o, e) => { gmcTest.StopAllAnimations(); };

            btnStartList.Click += (o, e) => { gmcTest1.StartPlayList(); };
            btnStopList.Click += (o, e) => gmcTest1.StopAllAnimations();
            btnPauseList.Click += (o, e) => gmcTest1.PauseAnimation();
            btnResumeList.Click += (o, e) => gmcTest1.ResumeAnimation();
            btnPrev.Click += (o, e) => gmcTest1.Previous();
            btnNext.Click += (o, e) => gmcTest1.Next();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            cbFromData.ItemsSource = allShapes;
            cbToData.ItemsSource = allShapes;
            cbFromData.SelectedIndex = 0;
            cbToData.SelectedIndex = 2;
        }

    }

    public struct ShapeItem
    {
        public string Name { get; set; }
        public string Data { get; set; }
    }
}