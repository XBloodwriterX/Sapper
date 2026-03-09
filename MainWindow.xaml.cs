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

namespace Saper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random _rnd = new Random();
        Field[,] _fields = new Field[10, 10];
        bool _isStart = true;

        public MainWindow()
        {
            InitializeComponent();

            for (int i = 0; i < 10; i++)
            {
                MainGrid.RowDefinitions.Add(new RowDefinition());
                MainGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Field btn = new Field
                    {
                        Value = 0,
                    };
                    btn.Click += Field_Click;
                    _fields[i, j] = btn;
                    MainGrid.Children.Add(btn);
                    Grid.SetColumn(btn, i);
                    Grid.SetRow(btn, j);
                }
            }
        }

        private void Field_Click(object sender, RoutedEventArgs e)
        {
            Field field = (Field)sender;
            if (field.Value == 9)
                ShowGrid();

            int startX = Grid.GetColumn(field);
            int startY = Grid.GetRow(field);
            if (_isStart)
            {
                FillWithBombs(startX, startY);
                OpenField(startX, startY);
                _isStart = false;
            }
            else
                OpenField(startX, startY);
        }

        private void FillWithBombs(int startX, int startY)
        {
            int bombsNumber = 10;
            while (bombsNumber > 0)
            {
                int x = _rnd.Next(10);
                int y = _rnd.Next(10);
                if (x >= startX-1 && x <= startX+1 && y >= startY-1 && y <= startY+1)
                    continue;

                if (_fields[x, y].Value != 9)
                {
                    bombsNumber--;
                    _fields[x, y].Value = 9;
                    for (int i = x - 1; i <= x + 1; i++)
                    {
                        for (int j = y - 1; j <= y + 1; j++)
                        {
                            if (i < 0 || i > 9 || j < 0 || j > 9)
                                continue;

                            if (_fields[i, j].Value != 9)
                                _fields[i, j].Value++;
                        }
                    }
                }
            }
        }

        private void OpenField(int x, int y)
        {
            _fields[x, y].UncoverValue();
            if (_fields[x, y].Value == 0)
            {
                //foreach (var (_i, _j) in new (int, int)[] { (-1, 0), (0, 1), (1, 0), (0, -1) })
                //{
                //    (int i, int j) = (x + _i, y + _j);
                //}
                for (int i = x - 1; i <= x + 1; i++)
                    for (int j = y - 1; j <= y + 1; j++)
                        if (i >= 0 && i <= 9 && j >= 0 && j <= 9)
                            if (_fields[i, j].IsEnabled)
                                if (_fields[i, j].Value != 0)
                                    _fields[i, j].UncoverValue();
                                else
                                    OpenField(i, j);
            }
        }

        private void ShowGrid()
        {
            for (int i = 0; i < 10; i++)
                for (int j = 0; j < 10; j++)
                    _fields[i, j].UncoverValue();
        }
    }
}