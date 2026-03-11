using AppOrase.Data;
using AppOrase.Models;
using AppOrase.ViewModels;
using AppOrase.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;


namespace AppOrase
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private OraseDbContext _context = new OraseDbContext();
        private List<string> Continente = new List<string> { "Europa", "Asia", "Africa", "America de Nord", "America de Sud", "Australia", "Antarctica" };
        public MainWindow()
        {
            InitializeComponent();
            LoadTari();
            LoadOrase();
            LoadTariFilter();
            ContinentSearchCombo.ItemsSource = Continente;
            QuestPDF.Settings.License = LicenseType.Community;
        }
        private void LoadTari()
        {
            TariDataGrid.ItemsSource = _context.Tari.ToList();
        }

        private void LoadOrase()
        {
            var orase = _context.Orase.Include(o => o.Tara).ToList();
            OraseDataGrid.ItemsSource = orase.Select(o => new OrasViewModel
            {
                CodOras = o.CodOras,
                Denumire = o.Denumire,
                NumarulLocuitori = o.NumarulLocuitori,
                DenumireTara = o.Tara != null ? o.Tara.Denumire : null
            }).ToList();
        }

        private void LoadTariFilter()
        {
            TariFilterCombo.ItemsSource = _context.Tari.ToList();
        }

        private void FilterOraseByTara(object sender, SelectionChangedEventArgs e)
        {
            if (TariFilterCombo.SelectedItem is Tara tara)
            {
                var orase = _context.Orase.Where(o => o.CodTara == tara.CodTara).Include(o => o.Tara).ToList();
                OraseDataGrid.ItemsSource = orase.Select(o => new OrasViewModel
                {
                    CodOras = o.CodOras,
                    Denumire = o.Denumire,
                    NumarulLocuitori = o.NumarulLocuitori,
                    DenumireTara = o.Tara != null ? o.Tara.Denumire : null
                }).ToList();
            }
            else
            {
                LoadOrase();
            }
        }

        // Gestionare Țări
        private void AddTara_Click(object sender, RoutedEventArgs e)
        {
            var window = new TaraWindow();
            if (window.ShowDialog() == true)
            {
                _context.Tari.Add(window.Tara);
                _context.SaveChanges();
                LoadTari();
                LoadTariFilter(); // Actualizează filtrul
            }
        }

        private void EditTara_Click(object sender, RoutedEventArgs e)
        {
            if (TariDataGrid.SelectedItem is Tara selected)
            {
                var window = new TaraWindow(selected);
                if (window.ShowDialog() == true)
                {
                    _context.SaveChanges();
                    LoadTari();
                }
            }
        }

        private void DeleteTara_Click(object sender, RoutedEventArgs e)
        {
            if (TariDataGrid.SelectedItem is Tara selected && MessageBox.Show("Confirm ștergere? Aceasta va afecta orașele asociate!", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Tari.Remove(selected);
                _context.SaveChanges();
                LoadTari();
                LoadOrase(); // Actualizează orașe
            }
        }

        private void TariDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = TariDataGrid.SelectedItem != null;
            EditTaraBtn.IsEnabled = hasSelection;
            DeleteTaraBtn.IsEnabled = hasSelection;
            EditTaraMenu.IsEnabled = hasSelection;
            DeleteTaraMenu.IsEnabled = hasSelection;
            EditTaraToolbar.IsEnabled = hasSelection;
            DeleteTaraToolbar.IsEnabled = hasSelection;
        }

        // Gestionare Orașe (similar)
        private void AddOras_Click(object sender, RoutedEventArgs e)
        {
            var window = new OrasWindow(_context); // Trece _context pentru a încărca țări în ComboBox
            if (window.ShowDialog() == true)
            {
                _context.Orase.Add(window.Oras);
                _context.SaveChanges();
                LoadOrase();
            }
        }

        private void EditOras_Click(object sender, RoutedEventArgs e)
        {
            if (OraseDataGrid.SelectedItem is OrasViewModel selected)
            {
                var oras = _context.Orase.FirstOrDefault(o => o.CodOras == selected.CodOras);
                if (oras != null)
                {
                    var window = new OrasWindow(_context, oras);
                    if (window.ShowDialog() == true)
                    {
                        _context.SaveChanges();
                        LoadOrase();
                    }
                }
            }
        }

        private void DeleteOras_Click(object sender, RoutedEventArgs e)
        {
            if (OraseDataGrid.SelectedItem is OrasViewModel selected && MessageBox.Show("Confirm ștergere?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var oras = _context.Orase.FirstOrDefault(o => o.CodOras == selected.CodOras);
                if (oras != null)
                {
                    _context.Orase.Remove(oras);
                    _context.SaveChanges();
                    LoadOrase();
                }
            }
        }

        private void OraseDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = OraseDataGrid.SelectedItem != null;
            EditOrasBtn.IsEnabled = hasSelection;
            DeleteOrasBtn.IsEnabled = hasSelection;
            EditOrasMenu.IsEnabled = hasSelection;
            DeleteOrasMenu.IsEnabled = hasSelection;
            EditOrasToolbar.IsEnabled = hasSelection;
            DeleteOrasToolbar.IsEnabled = hasSelection;
        }

        // Reîmprospătări
        private void RefreshTari_Click(object sender, RoutedEventArgs e) { LoadTari(); }
        private void RefreshOrase_Click(object sender, RoutedEventArgs e) { LoadOrase(); }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTari();
            LoadOrase();
            LoadTariFilter();
            RapoarteDataGrid.ItemsSource = null; // Curăță raportul
            OrasePragResultsGrid.ItemsSource = null;
            TariContinentResultsGrid.ItemsSource = null;
            MessageBox.Show("Date reîmprospătate!");
        }

        // Ieșire
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Despre
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Aplicație Orase\nVersiune 1.0\nDezvoltată de Dobrovolschi Maxim\nFolosește EF Core cu SQLite pentru gestionarea datelor.", "Despre");
        }

        // Imprimare raport (imprimă DataGrid-ul curent din tabul Rapoarte)
        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            if (RapoarteDataGrid.ItemsSource == null)
            {
                MessageBox.Show("Generează un raport mai întâi!");
                return;
            }

            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                FlowDocument doc = new FlowDocument();
                Table table = new Table();
                doc.Blocks.Add(table);

                // Adaugă header
                TableRow headerRow = new TableRow();
                foreach (var column in RapoarteDataGrid.Columns)
                {
                    headerRow.Cells.Add(new TableCell(new Paragraph(new Run(column.Header.ToString()))));
                }
                table.RowGroups.Add(new TableRowGroup());
                table.RowGroups[0].Rows.Add(headerRow);

                // Adaugă date
                foreach (var item in RapoarteDataGrid.Items)
                {
                    TableRow dataRow = new TableRow();
                    var props = item.GetType().GetProperties();
                    foreach (var prop in props)
                    {
                        dataRow.Cells.Add(new TableCell(new Paragraph(new Run(prop.GetValue(item)?.ToString() ?? ""))));
                    }
                    table.RowGroups[0].Rows.Add(dataRow);
                }

                IDocumentPaginatorSource idpSource = doc;
                printDialog.PrintDocument(idpSource.DocumentPaginator, "Raport Orase");
            }
        }

        // Căutări
        private void SearchOrasePrag_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(PragTextBox.Text, out int prag))
            {
                var rezultate = _context.Orase.Include(o => o.Tara)
                    .Where(o => o.NumarulLocuitori > prag)
                    .Select(o => new OrasViewModel
                    {
                        Denumire = o.Denumire,
                        NumarulLocuitori = o.NumarulLocuitori,
                        DenumireTara = o.Tara != null ? o.Tara.Denumire : null
                    }).ToList();
                OrasePragResultsGrid.ItemsSource = rezultate;
                MainTabControl.SelectedIndex = 2;
            }
            else
            {
                MessageBox.Show("Introdu un număr valid pentru prag!");
            }
        }

        private void SearchTariContinent_Click(object sender, RoutedEventArgs e)
        {
            if (ContinentSearchCombo.SelectedItem is string continent)
            {
                var rezultate = _context.Tari
                    .Where(t => t.Continent == continent)
                    .ToList();
                TariContinentResultsGrid.ItemsSource = rezultate;
                MainTabControl.SelectedIndex = 2; // Selectează tabul Căutări
            }
            else
            {
                MessageBox.Show("Selectează un continent!");
            }
        }

        // Rapoarte
        private void ReportTariOrase_Click(object sender, RoutedEventArgs e)
        {
            var raport = _context.Tari
                .GroupJoin(_context.Orase, t => t.CodTara, o => o.CodTara, (t, orase) => new RaportTaraOraseViewModel
                {
                    CodTara = t.CodTara,
                    DenumireTara = t.Denumire,
                    Continent = t.Continent,
                    NumarOrase = orase.Count()
                }).ToList();
            RapoarteDataGrid.ItemsSource = raport;
            MainTabControl.SelectedIndex = 3;
        }

        private void ExportOrasePragPDF_Click(object sender, RoutedEventArgs e)
        {
            if (OrasePragResultsGrid.ItemsSource == null)
            {
                MessageBox.Show("Efectuează o căutare pentru orașe peste prag mai întâi!");
                return;
            }

            var dialog = new SaveFileDialog { Filter = "PDF Files|*.pdf" };
            if (dialog.ShowDialog() == true)
            {
                var rezultate = OrasePragResultsGrid.ItemsSource.Cast<OrasViewModel>().ToList();

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.Header().Text("Raport Orașe cu Populație peste Prag").FontSize(20);
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Text("Denumire");
                                header.Cell().Text("Număr Locuitori");
                                header.Cell().Text("Denumire Țară");
                            });
                            foreach (var item in rezultate)
                            {
                                table.Cell().Text(item.Denumire);
                                table.Cell().Text(item.NumarulLocuitoriFormatted);
                                table.Cell().Text(item.DenumireTara ?? "N/A");
                            }
                        });
                        page.Footer().Text($"Generat la: {DateTime.Now}");
                    });
                });
                document.GeneratePdf(dialog.FileName);
                MessageBox.Show("Exportat cu succes!");
            }
        }

        // Nou: Export pentru Țări pe continent
        private void ExportTariContinentPDF_Click(object sender, RoutedEventArgs e)
        {
            if (TariContinentResultsGrid.ItemsSource == null)
            {
                MessageBox.Show("Efectuează o căutare pentru țări după continent mai întâi!");
                return;
            }

            var dialog = new SaveFileDialog { Filter = "PDF Files|*.pdf" };
            if (dialog.ShowDialog() == true)
            {
                var rezultate = TariContinentResultsGrid.ItemsSource.Cast<Tara>().ToList();

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.Header().Text("Raport Țări după Continent").FontSize(20);
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Text("Cod Țară");
                                header.Cell().Text("Denumire");
                                header.Cell().Text("Continent");
                            });
                            foreach (var item in rezultate)
                            {
                                table.Cell().Text(item.CodTara.ToString());
                                table.Cell().Text(item.Denumire);
                                table.Cell().Text(item.Continent);
                            }
                        });
                        page.Footer().Text($"Generat la: {DateTime.Now}");
                    });
                });
                document.GeneratePdf(dialog.FileName);
                MessageBox.Show("Exportat cu succes!");
            }
        }

        // Export PDF (exemplu pentru raportul țări + număr orașe; duplică logica pentru altele)
        private void ExportPDF_Click(object sender, RoutedEventArgs e)
        {
            if (RapoarteDataGrid.ItemsSource == null)
            {
                MessageBox.Show("Generează un raport mai întâi!");
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog { Filter = "PDF Files|*.pdf" };
            if (dialog.ShowDialog() == true)
            {
                // Asumă raport țări + orașe
                var raport = RapoarteDataGrid.ItemsSource.Cast<RaportTaraOraseViewModel>().ToList();

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.Header().Text("Raport Țări și Număr de Orașe").FontSize(20);
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Text("Cod Țară");
                                header.Cell().Text("Denumire Țară");
                                header.Cell().Text("Continent");
                                header.Cell().Text("Număr Orașe");
                            });
                            foreach (var item in raport)
                            {
                                table.Cell().Text(item.CodTara.ToString());
                                table.Cell().Text(item.DenumireTara);
                                table.Cell().Text(item.Continent);
                                table.Cell().Text(item.NumarOrase.ToString());
                            }
                        });
                        page.Footer().Text($"Generat la: {DateTime.Now}");
                    });
                });
                document.GeneratePdf(dialog.FileName);
                MessageBox.Show("Exportat cu succes!");
            }
        }
    }
}