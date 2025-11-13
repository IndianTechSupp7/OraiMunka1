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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            MyTextBox.IsEnabled = MyCheckBox.IsChecked == true;
        }

        private void CheckBox_Checked_1(object sender, RoutedEventArgs e)
        {
            Rect.Fill = new SolidColorBrush(Colors.Red);
        }
        private void CheckBox_Unchecked_1(object sender, RoutedEventArgs e)
        {
            Rect.Fill = new SolidColorBrush(Colors.White);
        }

        private void RED_Checked(object sender, RoutedEventArgs e)
        {
            Rect.Fill = new SolidColorBrush(Colors.Red);

        }

        private void BLUE_Checked(object sender, RoutedEventArgs e)
        {
            Rect.Fill = new SolidColorBrush(Colors.Blue);

        }

        private void GREEN_Checked(object sender, RoutedEventArgs e)
        {
            Rect.Fill = new SolidColorBrush(Colors.Green);

        }
    }
}
