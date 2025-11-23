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

namespace kerdeses_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        List<QuestionClass> questions = new List<QuestionClass>();
        public MainWindow()
        {
            InitializeComponent();
            ReadInFile("questions.txt");
            lb_readIn.ItemsSource = questions;

        }

        private void ReadInFile(string fileName)
        {
            foreach (var item in File.ReadAllLines(fileName)) 
            {
                var slice = item.Split(";");
                string question = slice[0];
                string answer = slice[1];
                string correctAnswer = slice[2];

                QuestionClass qc = new QuestionClass(question, answer, correctAnswer);
                questions.Add(qc);

            }
        }

    }
}