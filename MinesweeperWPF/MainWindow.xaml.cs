using System;
using System.CodeDom;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MinesweeperWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        const int EASY = 10;
        const int NB_MINES_E = 10;
        const int NORMAL = 15;
        const int NB_MINES_N = 30;
        const int HARD = 25;
        const int NB_MINES_H = 60;

        private int gridSize;
        private int nbMines;
        private int nbCellsChecked;
        private int[,] matrix;
        public MainWindow()
        {
            InitializeComponent();
        }

        public void InitializeGame(int Difficulty, int NbMines)
        {
            gridSize = Difficulty;
            nbMines = NbMines;
            matrix = new int[gridSize, gridSize];
            nbCellsChecked = 0;
            GRDGame.Children.Clear();
            GRDGame.ColumnDefinitions.Clear();
            GRDGame.RowDefinitions.Clear();
            for (int i = 0; i < gridSize; i++)
            {
                GRDGame.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
                GRDGame.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) });
            }

            Place_Mine();
            Place_Number();

            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    Border b = new Border();
                    b.BorderThickness = new Thickness(1);
                    b.BorderBrush = new SolidColorBrush(Colors.LightBlue);
                    b.SetValue(Grid.RowProperty, j);
                    b.SetValue(Grid.ColumnProperty, i);
                    GRDGame.Children.Add(b);

                    Grid grid = new Grid();
                    b.Child = grid;

                    Label label = new Label();
                    if (matrix[i, j] != 0)
                    {
                        if (matrix[i, j] == -1)
                            label.Content = "💣";
                        else
                        label.Content = matrix[i, j];
                    }
                    label.Visibility = Visibility.Hidden;
                    grid.Children.Add(label);

                    Button button = new Button();
                    grid.Children.Add(button);
                    button.SetValue(Grid.RowProperty, 1);
                    button.SetValue(Grid.ColumnProperty, 1);
                    button.Click += Button_Click;
                }
            }

        }

        private UIElement GetUIElementFromPosition(Grid g, int col, int row)
        {
            return g.Children.Cast<UIElement>().First(e => Grid.GetRow(e) == row && Grid.GetColumn(e) == col);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Border b = (Border)VisualTreeHelper.GetParent(VisualTreeHelper.GetParent(button));
            int col = Grid.GetColumn(b);
            int row = Grid.GetRow(b);
            if (Check_Tile(col, row))
            {
                nbCellsChecked++;
                if (nbCellsChecked == (gridSize * gridSize) - nbMines)
                {
                    //game won
                    Win();
                }
            }
            
        }

        private bool Check_Tile(int col, int row)
        {
            Border b = (Border)GetUIElementFromPosition(GRDGame, col, row);
            Grid grid = (Grid)b.Child;
            Button button = (Button)GetUIElementFromPosition(grid, 1, 1);
            Label label = (Label)GetUIElementFromPosition(grid, 0, 0);
            if (button.Visibility == Visibility.Visible)
            {
                button.Visibility = Visibility.Hidden;
                label.Visibility = Visibility.Visible;
                if (matrix[col, row] == -1)
                {
                    //game lose
                    Lose();
                    return true;
                }
                else
                {
                    if (matrix[col, row] == 0)
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            for (int j = -1; j <= 1; j++)
                            {
                                if (!(i == 0 && j == 0))
                                {
                                    int dx = col + i;
                                    int dy = row + j;
                                    if (Inbound(dx, dy))
                                        if (Check_Tile(dx, dy))
                                        {
                                            nbCellsChecked++;
                                        }
                                }
                            }
                        }
                        return true;
                        }
                    else 
                    { 
                        nbCellsChecked++; 
                    }
                    if (nbCellsChecked == (gridSize * gridSize) - nbMines)
                    {
                        //game won
                        Win();
                        return true;
                    }
                }

            }
            return false;
        }

        private void Place_Mine()
        {
            int copy_nbMines = nbMines;
            Random rand2 = new Random();

            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    matrix[i, j] = 0;
                }
            }

            while (copy_nbMines != 0)
            {
                for (int i = 0; i < gridSize; i++)
                {
                    for (int j = 0; j < gridSize; j++)
                    {
                        int randChance = rand2.Next(10);
                        if (matrix[i, j] == 0 && copy_nbMines > 0 && randChance == 1)
                        {
                            copy_nbMines--;
                            matrix[i, j] = -1;
                        }
                    }
                }

            }
        }

        private void Place_Number()
        {
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    if (matrix[i, j] == -1)
                    {
                        for (int x = -1; x <= 1; x++)
                        {
                            for (int y = -1; y <= 1; y++)
                            {
                                if (!(x == 0 && y == 0))
                                {
                                    int dx = i + x;
                                    int dy = j + y;
                                    if (Inbound(dx, dy) && matrix[dx, dy] != -1)
                                        matrix[dx, dy]++;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void Win()
        {
            if (MessageBox.Show("You win ! Restart ?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Restart();
            }
            else
            {
                System.Windows.Application.Current.Shutdown();
            }
        }

        private void Lose()
        {
            if (MessageBox.Show("You lose ! Restart ?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Restart();
            }
            else
            {
                System.Windows.Application.Current.Shutdown();
            }
        }
        private bool Inbound(int x, int y)
        {
            return x >= 0 && x < gridSize && y >= 0 && y < gridSize;
        }

        private void Restart()
        {

            LBLName.Visibility = Visibility.Visible;
            CBXDifficulty.Visibility = Visibility.Visible;
            BTNLetsPlay.Visibility = Visibility.Visible;
            GRDGame.Visibility = Visibility.Hidden;
        }
        private void Lets_Play(object sender, RoutedEventArgs e)
        {
            if (CBXDifficulty.SelectedIndex == 0)
            {
                LBLName.Visibility = Visibility.Hidden;
                CBXDifficulty.Visibility = Visibility.Hidden;
                BTNLetsPlay.Visibility = Visibility.Hidden;
                GRDGame.Visibility = Visibility.Visible;
                InitializeGame(EASY, NB_MINES_E);
            }
            if (CBXDifficulty.SelectedIndex == 1)
            {
                LBLName.Visibility = Visibility.Hidden;
                CBXDifficulty.Visibility = Visibility.Hidden;
                BTNLetsPlay.Visibility = Visibility.Hidden;
                GRDGame.Visibility = Visibility.Visible;
                InitializeGame(NORMAL, NB_MINES_N);
            }
            if(CBXDifficulty.SelectedIndex == 2)
            {
                LBLName.Visibility = Visibility.Hidden;
                CBXDifficulty.Visibility = Visibility.Hidden;
                BTNLetsPlay.Visibility = Visibility.Hidden;
                GRDGame.Visibility = Visibility.Visible;
                InitializeGame(HARD, NB_MINES_H);
            }
        }

        private void GRDGame_Loaded(object sender, RoutedEventArgs e)
        {
            GRDGame.Visibility = Visibility.Hidden;
        }
    }
}
