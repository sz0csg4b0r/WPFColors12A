using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFColors12A
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            EgySimaSzinBeallitas();
            EgyAtmenetesSzinBeallitas();




        }

        private void EgyAtmenetesSzinBeallitas()
        {
            //színátmenet 45 - balfelső - jobbalsó 
            LinearGradientBrush brush = new LinearGradientBrush();

            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);

            brush.GradientStops.Add(new GradientStop(Colors.DarkBlue, 0.0));
            brush.GradientStops.Add(new GradientStop(Colors.LimeGreen, 1.0));

            kod2.Fill = brush;

            // keret
            kod2.Stroke = new SolidColorBrush(Colors.Black);
            kod2.StrokeThickness = 5;





        }

        private void EgySimaSzinBeallitas()
        {
            SolidColorBrush solidColorBrush = new SolidColorBrush(Colors.MidnightBlue);
            kod1.Fill = solidColorBrush;
        }
    }
}