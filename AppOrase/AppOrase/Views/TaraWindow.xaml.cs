using AppOrase.Models;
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

namespace AppOrase.Views
{
    /// <summary>
    /// Interaction logic for TaraWindow.xaml
    /// </summary>
    public partial class TaraWindow : Window
    {
        public Tara Tara { get; private set; }
        private bool isEdit;
        public List<string> Continente { get; } = new List<string> { "Europa", "Asia", "Africa", "America de Nord", "America de Sud", "Australia", "Antarctica" };
        public TaraWindow(Tara? tara = null)
        {
            InitializeComponent();
            ContinentCombo.ItemsSource = Continente;
            if (tara != null)
            {
                isEdit = true;
                Tara = tara;
                CodTaraTxt.Text = tara.CodTara.ToString();
                DenumireTxt.Text = tara.Denumire;
                ContinentCombo.SelectedItem = tara.Continent;
                CodTaraTxt.IsReadOnly = true;
            }
            else
            {
                Tara = new Tara();
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(DenumireTxt.Text))
            {
                MessageBox.Show("Denumire obligatorie!");
                return;
            }
            if (ContinentCombo.SelectedItem == null)
            {
                MessageBox.Show("Selectează continent!");
                return;
            }

            Tara.Denumire = DenumireTxt.Text;
            Tara.Continent = ContinentCombo.SelectedItem.ToString()!;

            if (!isEdit)
            {
                // CodTara auto-increment via EF (deoarece e int Key)
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
