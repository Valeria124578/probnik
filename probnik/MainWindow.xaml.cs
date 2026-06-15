using Microsoft.EntityFrameworkCore;
using probnik.Models;
using System.Buffers.Text;
using System.Collections.ObjectModel;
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

namespace probnik
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ProbnikContext basee = new ProbnikContext();
        ObservableCollection <Tovar> tovars = new ObservableCollection<Tovar> ();
        public MainWindow()
        {
            InitializeComponent();
            basee.Tovars.Load();
            tovars = basee.Tovars.Local.ToObservableCollection();
            TovarsList.ItemsSource = tovars;
            List<string> cat = new List<string>();
            cat.Add("Все диапазоны");
            cat.Add("0-10,99%");
            cat.Add("11-14,99%");
            cat.Add("15%");
            ListCat.ItemsSource = cat;
            ListCat.SelectedIndex = 0;
            txtUser.Text = Login.name + "\n" + Login.role;
            if (Login.role == "Авторизированный клиент" || Login.role == "Гость")
            {
                NoGuest.Visibility = Visibility.Collapsed;
                this.Height = 500;
            }
            if (Login.role == "Менеджер")
            {
                NetManager.Visibility = Visibility.Collapsed;
            }
        }

        private void Edit_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Login.role != "Администратор")
                return;
            if ((sender as StackPanel).DataContext is Tovar p)
            {
                AddTovar w = new AddTovar();
                w.DataContext = p;
                w.ShowDialog();
                basee.SaveChanges();
            }
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (Login.role != "Администратор")
                return;
            if ((sender as Button).DataContext is Tovar p)
            {
                MessageBoxResult result = MessageBox.Show("Удалить товар?",
                    "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    int count = basee.Orders.Count(x => x.TovarId == p.TovarId);
                    if (count == 0)
                    {
                        tovars.Remove(p);
                        basee.SaveChanges();
                        MessageBox.Show("Удаление выпонено!");
                        return;
                    }
                    MessageBox.Show("Товар удалить невозможно!");
                }
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                TovarsList.ItemsSource = tovars;
            }
            var list = tovars.Where(
                p => p.Name.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                     p.Description.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                     p.Manufacturer.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            TovarsList.ItemsSource = list;
        }

        private void Asc_Click(object sender, RoutedEventArgs e)
        {
            tovars = new ObservableCollection<Tovar>(
           tovars.OrderBy(p => p.Quantity)
            );
            TovarsList.ItemsSource = tovars;
        }

        private void Desc_Click(object sender, RoutedEventArgs e)
        {
            tovars = new ObservableCollection<Tovar>(
           tovars.OrderByDescending(p => p.Quantity)
            );

            TovarsList.ItemsSource = tovars;
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            Tovar p = new Tovar();
            AddTovar w = new AddTovar();
            w.DataContext = p;
            w.ShowDialog();
            if (w.DialogResult == true)
            {
                tovars.Add(p);

                basee.SaveChanges();
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            OrderWindow w = new OrderWindow();
            w.ShowDialog();
        }

        private void ListCat_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (ListCat.SelectedItem.ToString() == "Все диапазоны")
            {
                TovarsList.ItemsSource = tovars;
                return;
            }
            List<Tovar> list = new List<Tovar>();
            if (ListCat.SelectedItem.ToString() == "0-10,99%")
                list = tovars.Where(p => p.Discount <= 10.99).ToList();

            if (ListCat.SelectedItem.ToString() == "11-14,99%")
                list = tovars.Where(p => p.Discount >= 11 && p.Discount <= 14.99).ToList();

            if (ListCat.SelectedItem.ToString() == "15%")
                list = tovars.Where(p => p.Discount >= 15).ToList();
            TovarsList.ItemsSource = list;
        }
    }
}