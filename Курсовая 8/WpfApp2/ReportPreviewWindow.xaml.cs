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
using System.Windows.Shapes;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class ReportPreviewWindow : Window
    {
        private readonly FlowDocument _doc;
        public ReportPreviewWindow(FlowDocument doc)
        {
            InitializeComponent();
            _doc = doc;
            Viewer.Document = doc;
        }
        private void Print_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new PrintDialog();
            if (dlg.ShowDialog() == true)
            {
                _doc.PageWidth = dlg.PrintableAreaWidth;
                _doc.PageHeight = dlg.PrintableAreaHeight;
                dlg.PrintDocument(
                    ((IDocumentPaginatorSource)_doc).DocumentPaginator,
                    "Отчёт по выручке");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
