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
using Erohin_23_102_03.Entity;

namespace Erohin_23_102_03
{
    public partial class MainWindow : Window
    {
        private Entities db;

        public MainWindow()
        {
            InitializeComponent();
            db = new Entities();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchTextBox.Text.Trim();
            string sortOption = (SortComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            var query = db.Discipline.AsQueryable();

            // Фильтрация по названию дисциплины (поиск)
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(d => d.Title.Contains(searchText)); 
            }

            // Сортировка
            if (sortOption == "По возрастанию названия")
            {
                query = query.OrderBy(d => d.Title);
            }
            else if (sortOption == "По убыванию названия")
            {
                query = query.OrderByDescending(d => d.Title);
            }
            // без сортировки 

            var results = query.ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("Результаты поиска отсутствуют.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData.ItemsSource = null;
            }
            else
            {
                LoadData.ItemsSource = results;
            }
        }
    }
}
