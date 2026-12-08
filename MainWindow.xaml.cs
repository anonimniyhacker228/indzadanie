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
using System.Data;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int n = 15;
            int[,] a = new int[n, n];
            Random rand = new Random();

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = rand.Next(-100, 100);

            DataTable dt = new DataTable();
            for (int j = 0; j < n; j++)
                dt.Columns.Add(j.ToString(), typeof(int));

            for (int i = 0; i < n; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < n; j++)
                    row[j] = a[i, j];
                dt.Rows.Add(row);
            }

            dataGrid1.ItemsSource = dt.DefaultView;

            int m = int.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (a[i, n - 1 - i] < m)
                    m = a[i, n - 1 - i];
            }

            textBox1.Text = m.ToString();
        }
    }
}
