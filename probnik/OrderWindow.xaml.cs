using Microsoft.EntityFrameworkCore;
using probnik.Models;
using System;
using System.Buffers.Text;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace probnik
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        ProbnikContext basee = new ProbnikContext();
        ObservableCollection<Order> orders = new ObservableCollection<Order>();
        public OrderWindow()
        {
            InitializeComponent();
            basee.Orders.Include(o => o.Punkt).Include(o => o.Status).Load();
            orders = basee.Orders.Local.ToObservableCollection();
            OrdersList.ItemsSource = orders;
            if (Login.role == "Менеджер")
            {
                NetManager.Visibility = Visibility.Collapsed;
            }
        }

        private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Login.role != "Администратор")
                return;
            if ((sender as StackPanel).DataContext is Order o)
            {
                AddOrder w = new AddOrder();
                w.ListUser.ItemsSource = basee.Users.ToList();
                w.ListPunkt.ItemsSource = basee.Punkt.ToList();
                w.ListTovar.ItemsSource = basee.Tovars.ToList();
                w.ListStatus.ItemsSource = basee.Status.ToList();
                w.DataContext = o;
                w.ShowDialog();
                basee.SaveChanges();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Order o = new Order();
            AddOrder w = new AddOrder();
            w.ListUser.ItemsSource = basee.Users.ToList();
            w.ListPunkt.ItemsSource = basee.Punkt.ToList();
            w.ListTovar.ItemsSource = basee.Tovars.ToList();
            w.ListStatus.ItemsSource = basee.Status.ToList();
            w.DataContext = o;
            if (w.ShowDialog() == true)
            {
                orders.Add(o);
                basee.SaveChanges();
            }
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (Login.role != "Администратор")
                return;
            if ((sender as Button).DataContext is Order o)
            {
                MessageBoxResult result = MessageBox.Show("Удалить заказ?",
                    "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {

                    orders.Remove(o);
                    basee.SaveChanges();
                    MessageBox.Show("Удаление выпонено!");
                }

            }
        }
    }
}
