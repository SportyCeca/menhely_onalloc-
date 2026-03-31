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
using System.IO;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        List<Allat> allatok = new List<Allat>();

        public MainWindow()
        {
            InitializeComponent();
        }
        private void Betoltes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                allatok.Clear();
                string[] sorok = File.ReadAllLines("adatok.txt");

                foreach (string sor in sorok)
                {
                    string[] adatok = sor.Split(';');

                    Allat a = new Allat(
                        adatok[0],
                        adatok[1],
                        adatok[2],
                        Convert.ToInt32(adatok[3]),
                        Convert.ToDouble(adatok[4])
                    );
                    allatok.Add(a);
                }
                MessageBox.Show("sikeres betölts!"); 
            }
            catch
            {
                MessageBox.Show("hiba történt a fáljl olavasásakor");
            }
        }
        private void Osszes_Click(object sender, RoutedEventArgs e)
        {
            listBox.Items.Clear();

            foreach (Allat a in allatok)
            {
                listBox.Items.Add(a);
            }
        }
        private void Kutyak_Click(object sender, RoutedEventArgs e)
        {
            listBox.Items.Clear();

            foreach (Allat a in allatok)
            {
                if (a.Faj == "Kutya")
                {
                    listBox.Items.Add(a);
                }
            }
        }
        private void Macskak_Click(object sender, RoutedEventArgs e)
        {
            listBox.Items.Clear();

            foreach (Allat a in allatok)
            {
                if (a.Faj == "Macska")
                {
                    listBox.Items.Add(a);
                }
            }
        }
        private void Szures_Click(object sender, RoutedEventArgs e)
        {
            listBox.Items.Clear();
            string keres = nev.Text.ToLower();
            bool talalat = false;

            foreach (Allat a in allatok)
            {
                if (a.Nev.ToLower().Contains(keres))
                {
                    listBox.Items.Add(a);
                    talalat = true;
                }
            }

            if (!talalat)
            {
                listBox.Items.Add("Nincs ilyen nevű álat!");
            }
        }
        private void Atlag_Click(object sender, RoutedEventArgs e)
        {
            if (allatok.Count == 0)
            {
                MessageBox.Show("nincsen adat!");
                return;
            }
            int osszeg = 0;

            foreach (Allat a in allatok)
            {
                osszeg += a.Kor;
            }

            double atlag = (double)osszeg / allatok.Count;

            MessageBox.Show("Átlag életkor: " + atlag);
        }
    }
}