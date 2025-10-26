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

namespace WpfApp4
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

        private void c2(object sender, SelectionChangedEventArgs e)
        {
            int sum = 0;

            int NumOfNights = (leave.SelectedDate.Value - arivel.SelectedDate.Value).Days;
            text_nights.Text  = "Nights: " + NumOfNights;

            for (DateTime i = arivel.SelectedDate.Value; i<leave.SelectedDate.Value; i = i.AddDays(1))
            {
                if (i.DayOfWeek == DayOfWeek.Friday)
                    sum += 900;
                else
                    sum += 500;
            }

            text_pay.Text = "Payment: " +sum;
        }
    }
}