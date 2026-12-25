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
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace posuda
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly Brush brush = new SolidColorBrush(Color.FromRgb(255, 250, 205));

        private List<DishView> _allDish;
        private int _selectedManufactureId;
        private string _searchText = "";
        private string _sortField = "";
        private bool _sortAsc = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            using(PosudaContext db = new PosudaContext())
            {
                cmbFiltr.DisplayMemberPath = "ManufacturerName";
                cmbFiltr.ItemsSource = db.Manufacturers.ToList();

                List<Dish> dishes = db.Dishes.Include(o => o.Category).Include(o => o.Manufacturer).ToList();

                _allDish = new List<DishView>();

                foreach(Dish d in dishes)
                {
                    DishView dishView = new DishView();
                    dishView.DishId = d.DishId;
                    dishView.Article = d.Article;
                    dishView.DishName = d.DishName;
                    dishView.Price = d.Price;
                    dishView.StockQuantity = d.StockQuantity;
                    dishView.ManufacturerId = d.ManufacturerId;
                     
                    dishView.ManufacturerName = d.Manufacturer.ManufacturerName;
                    dishView.CategoryName = d.Category.CategoryName;

                    _allDish.Add(dishView);
                }
            }
            ApplyView();
        }

        public void ApplyView()
        {
            List<DishView> list = new List<DishView>();

            foreach (DishView d in _allDish)
            {
                if(_selectedManufactureId == 0 || _selectedManufactureId == d.ManufacturerId)
                    list.Add(d);
            }

            foreach(DishView d in _allDish) 
                d.IsMatch = false;

            if(_searchText != "")
            {
                foreach(DishView d in list)
                {
                    bool match = false;

                    if (_searchText != null && d.ManufacturerName.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0) d.IsMatch = true; 
                    if(_searchText != null && d.Article.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0) match = true;
                    if(_searchText != null && d.DishName.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0) match = true;
                    if(_searchText != null && d.CategoryName.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0) match = true;

                    d.IsMatch = match;
                }
            }

            if (_sortField == "CategoryName")
                list = list.OrderBy(d => d.CategoryName).ToList();
            else if (_sortField == "DishName")
                list = list.OrderBy(d => d.DishName).ToList();
            else if (_sortField == "ManufacturerName")
                list = list.OrderBy(d => d.ManufacturerName).ToList();

            if(_sortField != "" && _sortAsc == false)
                list.Reverse();

            dgOrder.ItemsSource = null;
            dgOrder.ItemsSource = list;
        }

        private void btnFiltr_Click(object sender, RoutedEventArgs e)
        {
            Manufacturer m = cmbFiltr.SelectedItem as Manufacturer;
            if (m != null)
                _selectedManufactureId = m.ManufacturerId;
            else
                _selectedManufactureId = 0;


            ApplyView();
        }

        private void btnAll_Click(object sender, RoutedEventArgs e)
        {
            _selectedManufactureId = 0;
            cmbFiltr.SelectedIndex = -1;
            ApplyView();
        }

        private void btnSerch_Click(object sender, RoutedEventArgs e)
        {
            if (tbSearch.Text != "")
                _searchText = tbSearch.Text;
            else
                _searchText = "";


            ApplyView();
        }

        private void dgOrder_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            DishView dishes = e.Row.Item as DishView;
            if(dishes != null && dishes.IsMatch) 
                e.Row.Background = brush;
            else
                e.Row.Background = Brushes.Transparent;

        }

        private void rbAsc_Checked(object sender, RoutedEventArgs e)
        {
            string tag  = "";
            ListBoxItem item = lstBox.SelectedItem as ListBoxItem;
            if (item != null)
            {
                if(item.Tag != null)
                    tag = item.Tag.ToString();
            }

            if (tag == "")
            {
                rbAsc.IsChecked = false;
                rbDesc.IsChecked = false;
                _sortField = "";

                MessageBox.Show("131231231");
                ApplyView();
                return;
            }

            _sortField = tag;
            if (rbAsc.IsChecked == true)
                _sortAsc = true;
            else 
                _sortAsc = false;

            ApplyView();
        }
    }
}