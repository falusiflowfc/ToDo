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

namespace ToDo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            toDo.Items.Add("Etesd meg a kutyát!");
            toDo.Items.Add("Vidd ki a szemetet!");
            toDo.Items.Add("Mosogass el!");
            toDo.Items.Add("Nyírd le a füvet!");
            toDo.Items.Add("Takaríts ki!");
            toDo.SelectedIndex = 0;
        }
        private void AddItem(object sender, RoutedEventArgs e)
        {
            if (newToDo.Text != null)
            {
                toDo.Items.Add (newToDo.Text);
            }
            else
            {
                MessageBox.Show("You can't add new item! Check your input field!", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
            newToDo.Clear();
        }
        private void Up(object sender, RoutedEventArgs e)
        {
            int index = toDo.SelectedIndex;

            if (index > 0)
            {
                var item = toDo.Items[index];
                toDo.Items.RemoveAt(index);
                toDo.Items.Insert(index - 1, item);
                toDo.SelectedIndex = index - 1;
            }
            else
            {
                MessageBox.Show("The selected item is at the highest possible position.", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
        }
        private void Down(object sender, RoutedEventArgs e)
        {
            int index = toDo.SelectedIndex;
            int lastindex = toDo.Items.Count - 1;

            if (index > 0 && index != lastindex)
            {
                var item = toDo.Items[index];
                toDo.Items.RemoveAt(index);
                toDo.Items.Insert(index + 1, item);
                toDo.SelectedIndex = index + 1;
            }
            else
            {
                MessageBox.Show("The selected item is at the lowest possible position.", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
        }
        private void Copy(object sender, RoutedEventArgs e)
        {
           if (toDo.Items.Count > 0 || toDo.SelectedIndex >= 0)
           {
                done.Items.Add(toDo.SelectedItem);
           }
           else
           {
                MessageBox.Show("Your did not selected any item!", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
           }
        }
        private void Modify(object sender, RoutedEventArgs e)
        {
            if (newToDo.Text == null || newToDo.Text == "")
            {
                MessageBox.Show("Your typing field is empty!", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
            else
            {
                toDo.Items[toDo.SelectedIndex] = newToDo.Text;
                newToDo.Clear();
            }
        }
        private void Order(object sender, RoutedEventArgs e)
        {
            if (toDo.Items.Count == 0)
            {
                MessageBox.Show("Your ToDo list is empty!", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
            else
            {
                var lista = toDo.Items.Cast<string>().ToList();
                lista.Sort();
                toDo.Items.Clear();
                foreach (var i in lista)
                {
                    toDo.Items.Add(i);
                }
            }
        }
        private void OrderDes(object sender, RoutedEventArgs e)
        {
            if (toDo.Items.Count == 0)
            {
                MessageBox.Show("Your ToDo list is empty!", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
            else
            {
                var lista = toDo.Items.Cast<string>().ToList();
                lista.Sort();
                lista.Reverse();
                toDo.Items.Clear();
                foreach (var i in lista)
                {
                    toDo.Items.Add(i);
                }
            }
        }
        private void DeleteItem(object sender, RoutedEventArgs e)
        {
            if (toDo.Items.Count > 0)
            {
                toDo.Items.Remove(toDo.SelectedItem);
            }
            else
            {
                MessageBox.Show("Your list is empty!", "Exit", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            }
        }
        private void Exit(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}