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
using System.Windows.Navigation;
using System.Windows.Shapes;
using ClassLibrary1;

namespace pr_2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Builder builder = new Builder();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void butRoll_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                var inputWindow = new InputWindow("Расчет обоев", new string[] {
                    "Ширина комнаты (м):", "4",
                    "Длина комнаты (м):", "5",
                    "Высота комнаты (м):", "2.7",
                    "Ширина окна (м):", "1.5",
                    "Высота окна (м):", "1.2",
                    "Ширина двери (м):", "0.9",
                    "Высота двери (м):", "2.0",
                    "Ширина рулона (м):", "0.53"
                });

                if (inputWindow.ShowDialog() == true)
                {
                    double roomWidth = inputWindow.Values[0];
                    double roomLength = inputWindow.Values[1];
                    double roomHeight = inputWindow.Values[2];
                    double windowWidth = inputWindow.Values[3];
                    double windowHeight = inputWindow.Values[4];
                    double doorWidth = inputWindow.Values[5];
                    double doorHeight = inputWindow.Values[6];
                    double rollWidth = inputWindow.Values[7];

                    int rolls = builder.PasteWallpaper(roomWidth, roomLength, roomHeight,
                                                     windowWidth, windowHeight,
                                                     doorWidth, doorHeight, rollWidth);

                    MessageBox.Show($"Необходимо рулонов обоев: {rolls}", "Результат расчета");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        }

        private void butLin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
              
                var inputWindow = new InputWindow("Расчет линолеума", new string[] {
                    "Ширина комнаты (м):", "4",
                    "Длина комнаты (м):", "5",
                    "Ширина линолеума (м):", "2"
                });

                if (inputWindow.ShowDialog() == true)
                {
                    double roomWidth = inputWindow.Values[0];
                    double roomLength = inputWindow.Values[1];
                    double linoleumWidth = inputWindow.Values[2];

                    double meters = builder.LayLinoleum(roomWidth, roomLength, linoleumWidth);

                    MessageBox.Show($"Необходимо метров линолеума: {meters:F2}", "Результат расчета");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void butBan_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                var inputWindow = new InputWindow("Расчет краски для потолка", new string[] {
                    "Ширина комнаты (м):", "4",
                    "Длина комнаты (м):", "5",
                    "Расход краски (л/м²):", "0.15",
                    "Объем банки (л):", "2.5"
                });

                if (inputWindow.ShowDialog() == true)
                {
                    double roomWidth = inputWindow.Values[0];
                    double roomLength = inputWindow.Values[1];
                    double consumption = inputWindow.Values[2];
                    double canVolume = inputWindow.Values[3];

                    int cans = builder.CeilingPainting(roomWidth, roomLength, consumption, canVolume);

                
                MessageBox.Show($"Необходимо банок краски: {cans}", "Результат расчета");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
}
    }

    public class InputWindow : Window
{
    public double[] Values { get; private set; }
    private TextBox[] textBoxes;

    public InputWindow(string title, string[] labelsAndDefaults)
    {
        Title = title;
        Width = 500;
        Height = 600;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;

        var stackPanel = new StackPanel { Margin = new Thickness(15) };

        int fieldCount = labelsAndDefaults.Length / 2;
        Values = new double[fieldCount];
        textBoxes = new TextBox[fieldCount];

        for (int i = 0; i < fieldCount; i++)
        {
            stackPanel.Children.Add(new TextBlock
            {
                Text = labelsAndDefaults[i * 2],
                Margin = new Thickness(0, 5, 0, 2)
            });

            textBoxes[i] = new TextBox
            {
                Text = labelsAndDefaults[i * 2 + 1],
                Margin = new Thickness(0, 0, 0, 10)
            };
            stackPanel.Children.Add(textBoxes[i]);
        }

        var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };

        var calcButton = new Button
        {
            Content = "Рассчитать",
            Margin = new Thickness(5),
            Padding = new Thickness(10, 5, 10, 5),
            Background = System.Windows.Media.Brushes.Pink
        };
        calcButton.Click += CalculateButton_Click;

        var cancelButton = new Button
        {
            Content = "Отмена",
            Margin = new Thickness(5),
            Padding = new Thickness(10, 5, 10, 5)
        };
        cancelButton.Click += (s, e) => { DialogResult = false; };

        buttonPanel.Children.Add(calcButton);
        buttonPanel.Children.Add(cancelButton);

        stackPanel.Children.Add(buttonPanel);
        Content = stackPanel;
    }

    private void CalculateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            for (int i = 0; i < textBoxes.Length; i++)
            {
                if (!double.TryParse(textBoxes[i].Text, out double value) || value <= 0)
                {
                    MessageBox.Show($"Некорректное значение в поле {i + 1}. Введите положительное число.");
                    return;
                }
                Values[i] = value;
            }
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка ввода: {ex.Message}");
        }
    }
}
}
    



    

       

       

        





