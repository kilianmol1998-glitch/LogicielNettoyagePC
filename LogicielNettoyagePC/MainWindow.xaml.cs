using System.Diagnostics;
using System.IO;
using System.Net;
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

namespace LogicielNettoyagePC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
        
    {
        string version = "1.0.0";
            // Récupérer le chemin du dossier temporaire de Windows

        public DirectoryInfo winTemp;
        // Récupérer le chemin du dossier temporaire de l'application
        public DirectoryInfo appTemp;

        public MainWindow()
        {
            InitializeComponent();
            // Initialiser les variables pour les dossiers temporaires
            winTemp = new DirectoryInfo(@"C:\Windows\Temp");
            appTemp = new DirectoryInfo(System.IO.Path.GetTempPath());
            CheckActu();
            GetDate();
        }
        // Vérifier les actualités en ligne
        public void CheckActu()
        {
            // URL du fichier texte contenant les actualités
            string url = "http://localhost/siteweb/actu.txt";
            // Télécharger le contenu du fichier texte
            using (WebClient client = new WebClient())             
                {
                // Afficher les actualités dans l'interface utilisateur
                string actu = client.DownloadString(url);
                
                if(actu!=String.Empty)
                {   // Mettre à jour le contenu de l'interface utilisateur avec les actualités
                    actutxt.Content = actu;
                    
                    actutxt.Visibility = Visibility.Visible;
                    bandeau.Visibility = Visibility.Visible;

                }
            }
        }
        public void CheckVersion()
        {
            // URL du fichier texte contenant les actualités
            string url = "http://localhost/siteweb/version.txt";
            // Télécharger le contenu du fichier texte
            using (WebClient client = new WebClient())
            {
                // Afficher les actualités dans l'interface utilisateur
                string v =client.DownloadString(url);
                if (version != v)
                {
                    MessageBox.Show("Une nouvelle version est disponible !", "Mise à jour", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Votre logiciel est à jour !", "Mise à jour", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
            }
        }

        //calcul de la taille d'un dossier
        public long DirSize(DirectoryInfo dir)
        {

            return dir.GetFiles().Sum(fi => fi.Length) + dir.GetDirectories().Sum(di => DirSize(di));
        }

        //vider un dossier
        public void ClearTempData(DirectoryInfo di)
        {
            foreach (FileInfo fi in di.GetFiles())
            {
                try
                {
                    fi.Delete();
                    Console.WriteLine(fi.FullName);

                }
                catch (Exception ex)
                {
                    continue;
                }

            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                try
                {
                    // Supprimer le dossier et tout son contenu
                    dir.Delete(true);
                    Console.WriteLine(dir.FullName);

                }
                catch (Exception ex)
                {
                    continue;
                }


            }
        }
        private void Button_MAJ_Click(object sender, RoutedEventArgs e)
        {
            CheckVersion();
        }

        private void Button_Histo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("TODO: Créer page historique", "Historique", MessageBoxButton.OK, MessageBoxImage.Information);

        }

        private void Button_Web_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.test.com",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            { Console.WriteLine("Erreur" + ex.Message); }
        }

        private void Button_Analyser_Click(object sender, RoutedEventArgs e)
        {
            AnalyseFolders();
        }
        public void AnalyseFolders()
        {
            
            Console.WriteLine("Début de l'analyse...");
            long totalSize = 0;
            // Calculer la taille du dossier temporaire de l'application
            try
            {
                totalSize += DirSize(winTemp) / 1000000;
                totalSize += DirSize(appTemp) / 1000000;
            }
            catch (Exception ex)
            { Console.WriteLine("Impossible d'analyser les dossiers : " + ex.Message); }

            // Afficher la taille totale dans l'interface utilisateur
            espace.Content = totalSize + " Mb";
            // Mettre à jour le titre de l'analyse
            titre.Content= "Analyse effectuée !";
            // Afficher un message de fin d'analyse
            date.Content = DateTime.Today;
            // Enregistrer la date de l'analyse dans un fichier texte
            SaveDate();
        }

        public void GetDate()
        {
            // Récupérer la date de la dernière analyse à partir du fichier texte
            
                string dateFichier = File.ReadAllText("date.txt");
                if(dateFichier != String.Empty)
                {
                    date.Content = dateFichier;
            }

        }
        public void SaveDate()
        {
            // Enregistrer la date actuelle dans un fichier texte
            string date = DateTime.Today.ToString();
            File.WriteAllText("date.txt", date);
        }

        private void Button_Nettoyer_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Début du nettoyage...");
            btnClean.Content = "NETTOYAGE EN COURS";
            // Vider les dossiers temporaires presse papier
            Clipboard.Clear();
            // Vider les dossiers temporaires de Windows et de l'application
            try
            {
                ClearTempData(winTemp);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
            try
            {
                ClearTempData(appTemp);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
            // Afficher un message de fin de nettoyage
            btnClean.Content = "NETTOYAGE TERMINÉ";
            // Mettre à jour le titre et l'espace libéré
            titre.Content = "Nettoyage effectué !";
            espace.Content = "0 Mb";
        }
    }

}