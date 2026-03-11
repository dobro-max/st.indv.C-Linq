using AppOrase.Data;
using AppOrase.Models;
using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for OrasWindow.xaml
    /// </summary>
    public partial class OrasWindow : Window
    {
        public Oras Oras { get; private set; }
        private bool isEdit;
        private readonly OraseDbContext _context;
        public OrasWindow(OraseDbContext context, Oras? oras = null)
        {
            InitializeComponent();
            _context = context;
            TaraCombo.ItemsSource = _context.Tari.ToList();  // Încarcă țările din DB

            if (oras != null)
            {
                isEdit = true;
                Oras = oras;
                CodOrasTxt.Text = oras.CodOras.ToString();
                DenumireTxt.Text = oras.Denumire;
                NumarulLocuitoriTxt.Text = oras.NumarulLocuitori.ToString();
                TaraCombo.SelectedItem = _context.Tari.FirstOrDefault(t => t.CodTara == oras.CodTara);
            }
            else
            {
                Oras = new Oras();
            }

            // La inserare, CodOras e auto-generat de EF, deci nu-l setăm manual
            CodOrasTxt.IsReadOnly = true;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validări
            if (string.IsNullOrWhiteSpace(DenumireTxt.Text))
            {
                MessageBox.Show("Denumire obligatorie!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(NumarulLocuitoriTxt.Text, out int locuitori) || locuitori < 0)
            {
                MessageBox.Show("Numărul de locuitori trebuie să fie un număr întreg ≥ 0!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (TaraCombo.SelectedItem == null)
            {
                MessageBox.Show("Selectează o țară!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Dacă inserare nouă, verifică unicitate CodOras (dar fiind PK auto-increment, EF gestionează)
            if (!isEdit && _context.Orase.Any(o => o.CodOras == Oras.CodOras))
            {
                MessageBox.Show("Cod Oraș deja existent!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Salvează datele
            Oras.Denumire = DenumireTxt.Text;
            Oras.NumarulLocuitori = locuitori;
            Oras.CodTara = ((Tara)TaraCombo.SelectedItem).CodTara;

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
