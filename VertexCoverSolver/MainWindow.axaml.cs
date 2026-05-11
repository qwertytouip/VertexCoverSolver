using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.IO;
using VertexCoverSolver.Algorithms;
using VertexCoverSolver.Models;

namespace VertexCoverSolver
{
    public partial class MainWindow : Window
    {
        private Graph _graph = new Graph();
        private List<Vertex> _currentCover = new List<Vertex>();
        private IVertexCoverAlgorithm[] _algorithms = new IVertexCoverAlgorithm[]
        {
            new GreedyAlgorithm(),
            new ApproxVertexCoverAlgorithm(),
            new BacktrackingAlgorithm()
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ShowError(TextBox tb, string message)
        {
            tb.Text = "";
            tb.PlaceholderText = message;
            tb.Background = Brushes.LightPink;
        }

        private void ResetField(TextBox tb, string originalPlaceholder)
        {
            tb.Background = Brushes.White;
            tb.PlaceholderText = originalPlaceholder;
        }

        private void VertexIdTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            ResetField(VertexIdTextBox, "ID вершини (напр. 1, 2)");

            if (e.Key == Key.Enter)
            {

                if (string.IsNullOrWhiteSpace(VertexIdTextBox.Text))
                {
                    ShowError(VertexIdTextBox, "Введіть ID!");
                }
                else
                {
                    AddVertex_Click(null, null);
                }
                e.Handled = true;
            }
        }

        private void EdgeSourceTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            ResetField(EdgeSourceTextBox, "Звідки");

            if (e.Key == Key.Enter)
            {
                if (string.IsNullOrWhiteSpace(EdgeSourceTextBox.Text))
                {
                    ShowError(EdgeSourceTextBox, "ID!");
                }
                else
                {
                    EdgeDestinationsTextBox.Focus();
                }
                e.Handled = true;
            }
        }

        private void EdgeDestinationsTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            ResetField(EdgeDestinationsTextBox, "Куди (напр: 1, 2, 3)");

            if (e.Key == Key.Enter)
            {
                if (string.IsNullOrWhiteSpace(EdgeDestinationsTextBox.Text))
                {
                    ShowError(EdgeDestinationsTextBox, "ID!");
                }
                else
                {
                    AddEdge_Click(null, null);
                }
                e.Handled = true;
            }
        }

        private void AddVertex_Click(object sender, RoutedEventArgs e)
        {
            ResetField(VertexIdTextBox, "ID вершини (н-д: 1, 2)");

            string input = VertexIdTextBox.Text;

            if (string.IsNullOrWhiteSpace(input))
            {
                ShowError(VertexIdTextBox, "Введіть ID!");
                return;
            }

            string[] parts = input.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            bool hasError = false;

            List<int> validNewIds = new List<int>();

            foreach (string part in parts)
            {
                int id;
                if (int.TryParse(part.Trim(), out id) && id > 0)
                {
                    bool exists = false;
                    foreach (Vertex v in _graph.Vertices) { if (v.Id == id) exists = true; }
                    foreach (int existingId in validNewIds) { if (existingId == id) exists = true; }

                    if (exists == false)
                    {
                        validNewIds.Add(id);
                    }
                }
                else
                {
                    hasError = true;
                }
            }

            if (_graph.Vertices.Count + validNewIds.Count > 40)
            {
                ShowError(VertexIdTextBox, "Забагато точок (макс 40)!");
                return; 
            }

            foreach (int newId in validNewIds)
            {
                _graph.AddVertex(new Vertex(newId));
            }

            if (hasError)
            {
                ShowError(VertexIdTextBox, "Тільки числа > 0!");
            }
            else
            {
                VertexIdTextBox.Text = "";
            }

            ResetResultState();
            DrawGraph();
        }

        private void RemoveVertex_Click(object sender, RoutedEventArgs e)
        {
            string input = VertexIdTextBox.Text;
            if (string.IsNullOrWhiteSpace(input)) { ShowError(VertexIdTextBox, "Що видалити?"); return; }

            string[] parts = input.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                int id;
                if (int.TryParse(part.Trim(), out id) && id > 0)
                {
                    _graph.RemoveVertex(id);
                    Vertex toRemove = null;
                    foreach (Vertex v in _currentCover) { if (v.Id == id) toRemove = v; }
                    if (toRemove != null) _currentCover.Remove(toRemove);
                }
            }
            VertexIdTextBox.Text = "";
            ResetResultState();
            DrawGraph();
        }

        private void AddEdge_Click(object sender, RoutedEventArgs e)
        {
            ParseAndProcessEdges(true);
        }

        private void RemoveEdge_Click(object sender, RoutedEventArgs e)
        {
            ParseAndProcessEdges(false);
        }

        private void ParseAndProcessEdges(bool isAdding)
        {
            string sourceText = EdgeSourceTextBox.Text;
            string destText = EdgeDestinationsTextBox.Text;

            bool sourceEmpty = string.IsNullOrWhiteSpace(sourceText);
            bool destEmpty = string.IsNullOrWhiteSpace(destText);

            if (sourceEmpty) ShowError(EdgeSourceTextBox, "ID!");
            if (destEmpty) ShowError(EdgeDestinationsTextBox, "ID!");
            if (sourceEmpty || destEmpty) return;

            int sourceId;
            bool isSourceNumber = int.TryParse(sourceText.Trim(), out sourceId);
            
            if (isSourceNumber == false)
            {
                ShowError(EdgeSourceTextBox, "Число!");
                return;
            }

            Vertex v1 = null;
            foreach (Vertex v in _graph.Vertices) { if (v.Id == sourceId) v1 = v; }

            string[] dests = destText.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            bool missingDest = false;
            bool notNumberDest = false;
            
            List<Vertex> validV2s = new List<Vertex>();

            foreach (string d in dests)
            {
                int destId;
                if (int.TryParse(d.Trim(), out destId))
                {
                    Vertex v2 = null;
                    foreach (Vertex v in _graph.Vertices) { if (v.Id == destId) v2 = v; }
                    
                    if (v2 == null) missingDest = true;
                    else validV2s.Add(v2);
                }
                else
                {
                    notNumberDest = true;
                }
            }

            bool sourceMissing = (v1 == null);

            if (sourceMissing) ShowError(EdgeSourceTextBox, "Немає вершини!");
            
            if (notNumberDest) ShowError(EdgeDestinationsTextBox, "Тільки числа!");
            else if (missingDest) ShowError(EdgeDestinationsTextBox, "Немає вершини!");

            if (sourceMissing || notNumberDest || missingDest) return;

            if (isAdding)
            {
                foreach (Vertex v2 in validV2s)
                {
                    _graph.AddEdge(v1, v2);
                }
            }
            else
            {
                foreach (Vertex v2 in validV2s)
                {
                    _graph.RemoveEdge(v1.Id, v2.Id);
                }
            }

            EdgeDestinationsTextBox.Text = ""; 
            EdgeSourceTextBox.Focus();
            ResetResultState();
            DrawGraph();
        }

        private void Solve_Click(object sender, RoutedEventArgs e)
        {
            if (_graph.Edges.Count == 0)
            {
                ResultTextBlock.Text = "Додайте ребра!";
                return;
            }

            IVertexCoverAlgorithm algorithm = _algorithms[AlgorithmComboBox.SelectedIndex];
            AlgorithmResult result = algorithm.Solve(_graph);
            _currentCover = result.Cover;

            string vList = "";
            for (int i = 0; i < result.Cover.Count; i++)
            {
                vList += result.Cover[i].Id.ToString() + (i < result.Cover.Count - 1 ? ", " : "");
            }

            ResultTextBlock.Text = $"Метод: {algorithm.Name}\n" +
                                   $"Розмір: {result.Cover.Count} верш.\n" +
                                   $"Вершини: {vList}\n" +
                                   $"Час: {result.ExecutionTime.TotalMilliseconds} мс";
            DrawGraph();
            SaveButton.IsEnabled = true;
        }

        private void ClearGraph_Click(object sender, RoutedEventArgs e)
        {
            _graph = new Graph();
            _currentCover.Clear();
            ResultTextBlock.Text = "Очищено";
            DrawGraph();
            SaveButton.IsEnabled = false;
        }

        private void ResetResultState()
        {
            _currentCover.Clear();
            SaveButton.IsEnabled = false;
            ResultTextBlock.Text = "Граф змінено. Натисніть 'Знайти покриття'.";
        }

        private void GraphCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => DrawGraph();

        private void DrawGraph()
        {
            GraphCanvas.Children.Clear();
            if (_graph.Vertices.Count == 0) return;

            double w = GraphCanvas.Bounds.Width, h = GraphCanvas.Bounds.Height;
            double cX = w / 2, cY = h / 2, r = Math.Min(w, h) / 3;

            var pos = new Dictionary<int, Avalonia.Point>();
            double angle = 0, step = 2 * Math.PI / _graph.Vertices.Count;

            foreach (Vertex v in _graph.Vertices)
            {
                pos[v.Id] = new Avalonia.Point(cX + r * Math.Cos(angle), cY + r * Math.Sin(angle));
                angle += step;
            }

            foreach (Edge edge in _graph.Edges)
            {
                var p1 = pos[edge.Node1.Id];
                var p2 = pos[edge.Node2.Id];

                if (edge.Node1.Id == edge.Node2.Id)
                {
                    Ellipse loop = new Ellipse { Width = 30, Height = 30, Stroke = Brushes.Gray, StrokeThickness = 1.5 };
                    Canvas.SetLeft(loop, p1.X - 15); Canvas.SetTop(loop, p1.Y - 35);
                    GraphCanvas.Children.Add(loop);
                }
                else
                {
                    GraphCanvas.Children.Add(new Line { StartPoint = p1, EndPoint = p2, Stroke = Brushes.Gray, StrokeThickness = 1.5 });
                }
            }

            foreach (Vertex v in _graph.Vertices)
            {
                var p = pos[v.Id];
                bool isCov = false;
                foreach (Vertex cv in _currentCover) { if (cv.Id == v.Id) isCov = true; }

                Ellipse el = new Ellipse { Width = 46, Height = 46, Fill = isCov ? Brushes.Tomato : Brushes.LightSkyBlue, Stroke = Brushes.Black, StrokeThickness = 1.5 };
                Canvas.SetLeft(el, p.X - 23); Canvas.SetTop(el, p.Y - 23);
                GraphCanvas.Children.Add(el);

                TextBlock txt = new TextBlock { Text = v.Id.ToString(), FontWeight = FontWeight.Bold, FontSize = 14 };
                double offset = txt.Text.Length * 4.5;
                Canvas.SetLeft(txt, p.X - offset);
                Canvas.SetTop(txt, p.Y - 10);
                GraphCanvas.Children.Add(txt);
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Report.txt");
            await File.WriteAllTextAsync(path, $"Звіт: {DateTime.Now}\n{ResultTextBlock.Text}");
        }
    }
}