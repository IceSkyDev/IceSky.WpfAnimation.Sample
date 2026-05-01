using IceSky.WpfAnimation.Controls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// AnimatedItemsControlTest.xaml 的交互逻辑
    /// </summary>
    public partial class AnimatedItemsControlTest : UserControl
    {
        private int _index = 1;
        public ObservableCollection<string> Items { get; set; } = [];

        public AnimatedItemsControlTest()
        {
            InitializeComponent();
            DataContext = this;
            UpdateCount();
            for (int i = 1; i <= 10; i++)
            {
                Items.Add($"元素 {i}");
            }
            icVS.ItemsSource = Items;
            icVS0.ItemsSource = Items;
            icHS.ItemsSource = Items;
            icHS0.ItemsSource = Items;
            icW0.ItemsSource = Items;
            icW1.ItemsSource = Items;
            icU0.ItemsSource = Items;
            icU1.ItemsSource = Items;
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Items.Add($"元素 {Items.Count + 1}");
            Add(panelV);
            Add(panelH);
            Add(panelW);
            Add(panelU);
            //Add(panelG);
            //Add(panelD);
            _index++;
            UpdateCount();
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            Remove(panelV);
            Remove(panelH);
            Remove(panelW);
            Remove(panelU);
            //Remove(panelG);
            //Remove(panelD);
            if (_index > 1) _index--;
            UpdateCount();
            if (Items.Count > 0)
                Items.RemoveAt(Items.Count - 1);
        }

        private void Add(Panel panel)
        {
            var border = new Border
            {
                Child = new TextBlock
                {
                    Text = $"Item {_index}",
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                },
                Opacity = 0
            };
            panel.Children.Add(border);
        }

        private void Remove(Panel panel)
        {
            if (panel.Children.Count > 0)
                panel.Children.RemoveAt(0);
        }

        private void UpdateCount()
        {
            txtCount.Text = $"Count: {panelV.Children.Count}";
        }
    }
}
