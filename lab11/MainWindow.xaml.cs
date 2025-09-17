using System.Windows;
using System.Windows.Controls;

namespace lab11
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void MyTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (MyTreeView.SelectedItem is TreeViewItem selectedItem)
            {
                SelectedText.Text = selectedItem.Header.ToString();
            }
        }
    }
}
