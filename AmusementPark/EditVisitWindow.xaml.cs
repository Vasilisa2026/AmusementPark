using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AmusementPark
{
    /// <summary>
    /// Логика взаимодействия для EditVisitWindow.xaml
    /// </summary>
    public partial class EditVisitWindow : Window
    {
        private EditVisitViewModel viewModel;
        public bool ResultOk { get; private set; } = false;

        public EditVisitWindow(VisitWithDetails data)
        {
            viewModel = new EditVisitViewModel(data);
            InitializeComponent();
            DataContext = viewModel;
        }
        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            bool success = await viewModel.SaveAsync();
            if (success)
            {
                ResultOk = true;
                Close();
            }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }


}
