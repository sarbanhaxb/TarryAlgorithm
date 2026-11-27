
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TarryAlgorithmLab
{
    public partial class MainWindow : Window
    {
        private readonly TarryAlgorithm algorithm = new();

        private int currentStep = 0;

        private static readonly Point[] Positions =
        {
            new Point(80, 110),   // A
            new Point(290, 65),   // B
            new Point(180, 315),  // C
            new Point(525, 95),   // D
            new Point(455, 315),  // E
            new Point(660, 200)   // F
        };

        public MainWindow()
        {
            InitializeComponent();

            StartCombo.ItemsSource =
                new[] { "A", "B", "C", "D", "E", "F" };

            StartCombo.SelectedIndex = 0;

            ResetTraversal();
        }

        private static string Name(int vertex)
        {
            return ((char)('A' + vertex)).ToString();
        }

        private void ResetTraversal()
        {
            int start = StartCombo.SelectedIndex;

            if (start < 0)
                start = 0;

            algorithm.Run(start);
            currentStep = 0;

            DrawState();
        }

        private void Step_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentStep < algorithm.Moves.Count)
                currentStep++;

            DrawState();
        }

        private void RunAll_Click(
            object sender, RoutedEventArgs e)
        {
            currentStep = algorithm.Moves.Count;
            DrawState();
        }

        private void Reset_Click(
            object sender, RoutedEventArgs e)
        {
            ResetTraversal();
        }

        private void DrawState()
        {
            GraphCanvas.Children.Clear();

            int n = TarryAlgorithm.VertexCount;

            bool[,] used = new bool[n, n];
            bool[] visited = new bool[n];

            int current = algorithm.Start;
            visited[current] = true;

            var route = new List<string>
            {
                Name(current)
            };

            // Восстанавливаем состояние после currentStep
            for (int i = 0; i < currentStep; i++)
            {
                var move = algorithm.Moves[i];

                used[move.From, move.To] = true;
                visited[move.To] = true;

                current = move.To;
                route.Add(Name(current));
            }

            // Рисуем рёбра
            foreach (var edge in TarryAlgorithm.Edges)
            {
                int passes = 0;

                if (used[edge.From, edge.To])
                    passes++;

                if (used[edge.To, edge.From])
                    passes++;

                Brush color = passes switch
                {
                    0 => Brushes.SlateGray,
                    1 => Brushes.Goldenrod,
                    _ => Brushes.MediumSeaGreen
                };

                DrawLine(
                    Positions[edge.From],
                    Positions[edge.To],
                    color,
                    passes == 0 ? 2 : 4);

                // Сколько из двух направлений пройдено
                var midpoint = new Point(
                    (Positions[edge.From].X +
                     Positions[edge.To].X) / 2,
                    (Positions[edge.From].Y +
                     Positions[edge.To].Y) / 2);

                var label = new TextBlock
                {
                    Text = $"{passes}/2",
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Background = Brushes.White,
                    Foreground = Brushes.Black,
                    Padding = new Thickness(3)
                };

                Canvas.SetLeft(label, midpoint.X - 15);
                Canvas.SetTop(label, midpoint.Y - 12);

                GraphCanvas.Children.Add(label);
            }

            // Подсвечиваем последний переход
            if (currentStep > 0)
            {
                var last = algorithm.Moves[currentStep - 1];

                DrawLine(
                    Positions[last.From],
                    Positions[last.To],
                    Brushes.OrangeRed,
                    5);

                DrawArrow(
                    Positions[last.From],
                    Positions[last.To]);
            }

            // Рисуем вершины
            for (int i = 0; i < n; i++)
            {
                bool isCurrent = i == current;

                Brush fill = isCurrent
                    ? Brushes.OrangeRed
                    : visited[i]
                        ? Brushes.MediumSlateBlue
                        : Brushes.LightGray;

                var circle = new Ellipse
                {
                    Width = 48,
                    Height = 48,
                    Fill = fill,
                    Stroke = Brushes.White,
                    StrokeThickness = 2
                };

                Canvas.SetLeft(circle, Positions[i].X - 24);
                Canvas.SetTop(circle, Positions[i].Y - 24);

                GraphCanvas.Children.Add(circle);

                var text = new TextBlock
                {
                    Text = Name(i),
                    FontSize = 18,
                    FontWeight = FontWeights.Bold,
                    Foreground = visited[i]
                        ? Brushes.White
                        : Brushes.Black
                };

                Canvas.SetLeft(text, Positions[i].X - 7);
                Canvas.SetTop(text, Positions[i].Y - 12);

                GraphCanvas.Children.Add(text);
            }

            UpdateInformation(current, visited, route);
        }

        private void DrawLine(
            Point from, Point to,
            Brush color, double thickness)
        {
            var line = new Line
            {
                X1 = from.X,
                Y1 = from.Y,
                X2 = to.X,
                Y2 = to.Y,
                Stroke = color,
                StrokeThickness = thickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            GraphCanvas.Children.Add(line);
        }

        private void DrawArrow(Point from, Point to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double length = Math.Sqrt(dx * dx + dy * dy);

            if (length == 0)
                return;

            double ux = dx / length;
            double uy = dy / length;

            // Стрелка ближе к конечной вершине
            double x = from.X + dx * 0.70;
            double y = from.Y + dy * 0.70;

            var arrow = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(x, y),
                    new Point(
                        x - ux * 15 - uy * 8,
                        y - uy * 15 + ux * 8),
                    new Point(
                        x - ux * 15 + uy * 8,
                        y - uy * 15 - ux * 8)
                },
                Fill = Brushes.OrangeRed
            };

            GraphCanvas.Children.Add(arrow);
        }

        private void UpdateInformation(
            int current,
            bool[] visited,
            List<string> route)
        {
            int total = algorithm.Moves.Count;
            int visitedCount = visited.Count(x => x);

            if (currentStep == total)
            {
                StatusText.Text =
                    "Обход завершён.\n" +
                    "Маркер вернулся в " + Name(current) + ".";
            }
            else
            {
                StatusText.Text =
                    "Маркер находится в вершине " +
                    Name(current) + ".";
            }

            StatisticsText.Text =
                $"Шаг: {currentStep} из {total}\n" +
                $"Посещено вершин: {visitedCount} из " +
                $"{TarryAlgorithm.VertexCount}\n" +
                $"Передач маркера: {currentStep}\n" +
                $"Всего рёбер: {TarryAlgorithm.Edges.Length}";

            RouteText.Text = string.Join(" → ", route);

            HistoryList.Items.Clear();

            HistoryList.Items.Add(
                $"0. Старт в вершине {Name(algorithm.Start)}");

            for (int i = 0; i < currentStep; i++)
            {
                var move = algorithm.Moves[i];

                string description = move.FirstVisit
                    ? "новая вершина"
                    : move.ReturnToParent
                        ? "возврат к предшественнику"
                        : "передача маркера";

                HistoryList.Items.Add(
                    $"{i + 1,2}. {Name(move.From)} → " +
                    $"{Name(move.To)}: {description}");
            }

            if (currentStep == 0)
            {
                DescriptionText.Text =
                    "Маркер готов начать обход графа.";
            }
            else
            {
                var last = algorithm.Moves[currentStep - 1];

                DescriptionText.Text =
                    $"Переход {Name(last.From)} → " +
                    $"{Name(last.To)}. " +
                    (last.FirstVisit
                        ? "Вершина посещена впервые."
                        : last.ReturnToParent
                            ? "Возврат к предшественнику."
                            : "Использовано новое направление.");
            }

            if (HistoryList.Items.Count > 0)
            {
                HistoryList.ScrollIntoView(
                    HistoryList.Items[
                        HistoryList.Items.Count - 1]);
            }
        }
    }
}
