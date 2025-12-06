using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Homework15_Zlamanyuk_ISP_231
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer time = new DispatcherTimer();
        private TimeSpan r;
        public MainWindow()
        {
            InitializeComponent();
            r = TimeSpan.FromMinutes(25);
            timer.Text = r.ToString(@"mm\:ss");
            InitializeTimer();
        }
        private void InitializeTimer()
        {
            time.Interval = TimeSpan.FromSeconds(1);
            time.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (r > TimeSpan.Zero)
            {
                r = r.Subtract(TimeSpan.FromSeconds(1));
                timer.Text = r.ToString(@"mm\:ss");
            }
            else
            {
                time.Stop();
                MessageBox.Show("Время вышло.");
            }
        }
        private int Combobox()
        {
            var item = Combo.SelectedItem as ComboBoxItem;
            if (item.Content is string i)
            {
                return int.Parse(i.Replace(" мин", ""));
            }
            return 25;

        }
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            int n = Combobox();
            r = TimeSpan.FromMinutes(n);
            timer.Text = r.ToString(@"mm\:ss");
            time.Start();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            time.Stop();
            int n = Combobox();
            r = TimeSpan.FromMinutes(n);
            timer.Text = r.ToString(@"mm\:ss");
        }
    }
}