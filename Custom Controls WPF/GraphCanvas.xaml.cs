using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CustomControlsWPF
{
    /// <summary>
    /// Custom control for drawing graphs with multiple lines and optional grid.
    /// </summary>
    public class GraphCanvas : Canvas
    {
        #region Поля

        /// <summary>
        /// Stores the colors of the lines.
        /// </summary>
        private List<Brush> _lineColors = new List<Brush>();

        /// <summary>
        /// Current scale factor.
        /// </summary>
        private double _scale = 1.0;

        /// <summary>
        /// Current offset for panning.
        /// </summary>
        private double _offsetX = 0;
        private double _offsetY = 0;

        /// <summary>
        /// Variables for dragging the graph.
        /// </summary>
        private bool _isDragging = false;
        private Point _lastMousePosition;

        /// <summary>
        /// Crosshair lines.
        /// </summary>
        private Line _horizontalLine;
        private Line _verticalLine;

        /// <summary>
        /// Text block for displaying coordinates.
        /// </summary>
        private TextBlock _coordinatesText;

        /// <summary>
        /// Origin point for the coordinate system.
        /// </summary>
        private Point _origin = new Point(0, 0);

        /// <summary>
        /// Base step size for the grid.
        /// </summary>
        private const double BaseStep = 100.0;

        #endregion

        #region Свойства зависимостей

        /// <summary>
        /// Gets or sets the lines to be drawn.
        /// </summary>
        public List<List<Point>> Lines
        {
            get => (List<List<Point>>)GetValue(LinesProperty);
            set => SetValue(LinesProperty, value);
        }

        public static readonly DependencyProperty LinesProperty =
            DependencyProperty.Register(
                "Lines",
                typeof(List<List<Point>>),
                typeof(GraphCanvas),
                new PropertyMetadata(new List<List<Point>>(), OnLinesChanged));

        /// <summary>
        /// Gets or sets the thickness of the lines.
        /// </summary>
        public double LineThickness
        {
            get => (double)GetValue(LineThicknessProperty);
            set => SetValue(LineThicknessProperty, value);
        }

        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(
                "LineThickness",
                typeof(double),
                typeof(GraphCanvas),
                new PropertyMetadata(2.0));

        /// <summary>
        /// Gets or sets the size of the points.
        /// </summary>
        public double PointSize
        {
            get => (double)GetValue(PointSizeProperty);
            set => SetValue(PointSizeProperty, value);
        }

        public static readonly DependencyProperty PointSizeProperty =
            DependencyProperty.Register(
                "PointSize",
                typeof(double),
                typeof(GraphCanvas),
                new PropertyMetadata(5.0));

        /// <summary>
        /// Gets or sets a value indicating whether the grid should be displayed.
        /// </summary>
        public bool ShowGrid
        {
            get => (bool)GetValue(ShowGridProperty);
            set => SetValue(ShowGridProperty, value);
        }

        public static readonly DependencyProperty ShowGridProperty =
            DependencyProperty.Register(
                "ShowGrid",
                typeof(bool),
                typeof(GraphCanvas),
                new PropertyMetadata(true, OnVisualPropertyChanged));

        /// <summary>
        /// Gets or sets a value indicating whether ticks should be displayed.
        /// </summary>
        public bool ShowTicks
        {
            get => (bool)GetValue(ShowTicksProperty);
            set => SetValue(ShowTicksProperty, value);
        }

        public static readonly DependencyProperty ShowTicksProperty =
            DependencyProperty.Register(
                "ShowTicks",
                typeof(bool),
                typeof(GraphCanvas),
                new PropertyMetadata(true, OnVisualPropertyChanged));

        /// <summary>
        /// Gets or sets the axis display mode.
        /// </summary>
        public AxisDisplayMode AxisMode
        {
            get => (AxisDisplayMode)GetValue(AxisModeProperty);
            set => SetValue(AxisModeProperty, value);
        }

        public static readonly DependencyProperty AxisModeProperty =
            DependencyProperty.Register(
                "AxisMode",
                typeof(AxisDisplayMode),
                typeof(GraphCanvas),
                new PropertyMetadata(AxisDisplayMode.BottomLeft, OnAxisModeChanged));

        #endregion

        #region Конструктор

        /// <summary>
        /// Initializes a new instance of the <see cref="GraphCanvas"/> class.
        /// </summary>
        public GraphCanvas()
        {
            this.SizeChanged += (s, e) => OnCanvasSizeChanged();
            this.MouseMove += OnMouseMove;
            this.MouseWheel += OnMouseWheel;
            this.MouseDown += OnMouseDown;
            this.MouseUp += OnMouseUp;

            // Initialize crosshair and coordinate text
            _horizontalLine = new Line { Stroke = Brushes.Black, StrokeThickness = 1, Visibility = Visibility.Hidden };
            _verticalLine = new Line { Stroke = Brushes.Black, StrokeThickness = 1, Visibility = Visibility.Hidden };

            _coordinatesText = new TextBlock { Foreground = Brushes.Black, Visibility = Visibility.Hidden };

            this.Children.Add(_horizontalLine);
            this.Children.Add(_verticalLine);
            this.Children.Add(_coordinatesText);
        }

        #endregion

        #region Методы

        /// <summary>
        /// Handles changes to the Lines property.
        /// </summary>
        /// <param name="d">The dependency object.</param>
        /// <param name="e">The event arguments.</param>
        private static void OnLinesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var graphCanvas = d as GraphCanvas;
            if (graphCanvas != null)
            {
                graphCanvas._lineColors.Clear(); // Reset colors for new data
                graphCanvas.CalculateOrigin();
                graphCanvas.DrawGraph();
            }
        }

        /// <summary>
        /// Handles changes to visual-related properties.
        /// </summary>
        /// <param name="d">The dependency object.</param>
        /// <param name="e">The event arguments.</param>
        private static void OnVisualPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as GraphCanvas)?.DrawGraph();
        }

        /// <summary>
        /// Handles changes to the AxisMode property.
        /// </summary>
        /// <param name="d">The dependency object.</param>
        /// <param name="e">The event arguments.</param>
        private static void OnAxisModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var graphCanvas = d as GraphCanvas;
            if (graphCanvas != null)
            {
                graphCanvas.CalculateOrigin();
                graphCanvas.CenterGraph();
                graphCanvas.DrawGraph();
            }
        }

        /// <summary>
        /// Recalculates the origin point based on the axis mode.
        /// </summary>
        private void CalculateOrigin()
        {
            switch (AxisMode)
            {
                case AxisDisplayMode.BottomLeft:
                    _origin = new Point(0, ActualHeight);
                    break;
                case AxisDisplayMode.Centered:
                    _origin = new Point(ActualWidth / 2, ActualHeight / 2);
                    break;
                default:
                    _origin = new Point(0, ActualHeight);
                    break;
            }
        }

        /// <summary>
        /// Centers the graph programmatically for centered axis mode.
        /// </summary>
        private void CenterGraph()
        {
            if (AxisMode == AxisDisplayMode.Centered)
            {
                _offsetX = 0;
                _offsetY = 0;
            }
        }

        /// <summary>
        /// Handles the canvas size change event.
        /// </summary>
        private void OnCanvasSizeChanged()
        {
            CalculateOrigin();
            CenterGraph();
            DrawGraph();
        }

        /// <summary>
        /// Draws the graph based on the current Lines and other settings.
        /// </summary>
        private void DrawGraph()
        {
            this.Children.Clear();

            double canvasWidth = this.ActualWidth;
            double canvasHeight = this.ActualHeight;

            if (canvasWidth == 0 || canvasHeight == 0 || Lines == null || !Lines.Any())
                return;

            var validLines = Lines.Where(line => line != null && line.Any()).ToList();
            if (!validLines.Any())
                return;

            var random = new Random();
            while (_lineColors.Count < validLines.Count)
            {
                _lineColors.Add(new SolidColorBrush(
                    Color.FromRgb(
                        (byte)random.Next(0, 256),
                        (byte)random.Next(0, 256),
                        (byte)random.Next(0, 256))));
            }

            double step = BaseStep * _scale;

            if (ShowGrid)
            {
                DrawGrid(canvasWidth, canvasHeight, step);
            }

            DrawAxes(canvasWidth, canvasHeight, step);

            foreach (var line in validLines)
            {
                var color = _lineColors[validLines.IndexOf(line)];
                var polyline = new Polyline
                {
                    Stroke = color,
                    StrokeThickness = LineThickness
                };

                foreach (var point in line)
                {
                    double x = _origin.X + point.X * step + _offsetX;
                    double y = _origin.Y - point.Y * step + _offsetY;
                    polyline.Points.Add(new Point(x, y));

                    var ellipse = new Ellipse
                    {
                        Width = PointSize,
                        Height = PointSize,
                        Fill = color
                    };
                    Canvas.SetLeft(ellipse, x - PointSize / 2);
                    Canvas.SetTop(ellipse, y - PointSize / 2);
                    this.Children.Add(ellipse);
                }

                this.Children.Add(polyline);
            }

            if (!_horizontalLine.IsLoaded && !_verticalLine.IsLoaded)
            {
                this.Children.Add(_horizontalLine);
                this.Children.Add(_verticalLine);
                this.Children.Add(_coordinatesText);
            }
        }

        /// <summary>
        /// Draws the grid and ticks on the canvas.
        /// </summary>
        /// <param name="canvasWidth">The width of the canvas.</param>
        /// <param name="canvasHeight">The height of the canvas.</param>
        /// <param name="step">The step size for the grid.</param>
        private void DrawGrid(double canvasWidth, double canvasHeight, double step)
        {
            // Calculate the starting points for grid lines
            double startX = (_origin.X + _offsetX) % step;
            double startY = (_origin.Y + _offsetY) % step;

            // Draw vertical grid lines and X-axis labels
            for (double x = startX; x < canvasWidth; x += step)
            {
                var line = new Line
                {
                    X1 = x,
                    Y1 = 0,
                    X2 = x,
                    Y2 = canvasHeight,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1
                };
                this.Children.Add(line);

                // Add X-axis labels
                int xLabel = (int)((x - _origin.X - _offsetX) / step);
                var label = new TextBlock
                {
                    Text = xLabel.ToString(),
                    Foreground = Brushes.Black
                };
                Canvas.SetLeft(label, x + 2);
                Canvas.SetTop(label, _origin.Y + _offsetY + 2);
                this.Children.Add(label);
            }

            // Draw horizontal grid lines and Y-axis labels
            for (double y = startY; y < canvasHeight; y += step)
            {
                var line = new Line
                {
                    X1 = 0,
                    Y1 = y,
                    X2 = canvasWidth,
                    Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1
                };
                this.Children.Add(line);

                // Add Y-axis labels
                int yLabel = (int)((_origin.Y + _offsetY - y) / step);
                var label = new TextBlock
                {
                    Text = yLabel.ToString(),
                    Foreground = Brushes.Black
                };
                Canvas.SetLeft(label, _origin.X + _offsetX + 2);
                Canvas.SetTop(label, y - 10);
                this.Children.Add(label);
            }

            // Draw X-axis
            var xAxis = new Line
            {
                X1 = 0,
                Y1 = _origin.Y + _offsetY,
                X2 = canvasWidth,
                Y2 = _origin.Y + _offsetY,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            this.Children.Add(xAxis);

            // Draw Y-axis
            var yAxis = new Line
            {
                X1 = _origin.X + _offsetX,
                Y1 = 0,
                X2 = _origin.X + _offsetX,
                Y2 = canvasHeight,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            this.Children.Add(yAxis);
        }




        /// <summary>
        /// Draws the axes based on the current axis mode.
        /// </summary>
        /// <param name="canvasWidth">The width of the canvas.</param>
        /// <param name="canvasHeight">The height of the canvas.</param>
        /// <param name="step">The step size for the grid.</param>
        private void DrawAxes(double canvasWidth, double canvasHeight, double step)
        {
            // Draw X-axis
            var xAxis = new Line
            {
                X1 = 0,
                Y1 = _origin.Y + _offsetY,
                X2 = canvasWidth,
                Y2 = _origin.Y + _offsetY,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            this.Children.Add(xAxis);

            // Draw Y-axis
            var yAxis = new Line
            {
                X1 = _origin.X + _offsetX,
                Y1 = 0,
                X2 = _origin.X + _offsetX,
                Y2 = canvasHeight,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            this.Children.Add(yAxis);
        }

        /// <summary>
        /// Updates and redraws the crosshair and coordinates text.
        /// </summary>
        /// <param name="position">The current mouse position.</param>
        private void UpdateCrosshair(Point position)
        {
            double step = BaseStep * _scale;

            double realX = Math.Round((position.X - _origin.X - _offsetX) / step, 2);
            double realY = Math.Round((-position.Y + _origin.Y + _offsetY) / step, 2);

            _horizontalLine.X1 = 0;
            _horizontalLine.X2 = this.ActualWidth;
            _horizontalLine.Y1 = position.Y;
            _horizontalLine.Y2 = position.Y;
            _horizontalLine.Visibility = Visibility.Visible;

            _verticalLine.X1 = position.X;
            _verticalLine.X2 = position.X;
            _verticalLine.Y1 = 0;
            _verticalLine.Y2 = this.ActualHeight;
            _verticalLine.Visibility = Visibility.Visible;

            _coordinatesText.Text = $"X: {realX:F2}, Y: {realY:F2}";
            Canvas.SetLeft(_coordinatesText, position.X + 10);
            Canvas.SetTop(_coordinatesText, position.Y + 10);
            _coordinatesText.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Handles mouse movement to display crosshair and coordinates.
        /// </summary>
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition(this);

            if (_isDragging)
            {
                var deltaX = position.X - _lastMousePosition.X;
                var deltaY = position.Y - _lastMousePosition.Y;

                _offsetX += deltaX;
                _offsetY += deltaY;

                _lastMousePosition = position;
                DrawGraph();
                return;
            }

            UpdateCrosshair(position);
        }

        /// <summary>
        /// Handles mouse down to start dragging the graph.
        /// </summary>
        private void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                _isDragging = true;
                _lastMousePosition = e.GetPosition(this);
                this.CaptureMouse();
            }
        }

        /// <summary>
        /// Handles mouse up to stop dragging the graph.
        /// </summary>
        private void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                this.ReleaseMouseCapture();
            }
        }

        /// <summary>
        /// Handles mouse wheel events to zoom in or out.
        /// </summary>
        private void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                _scale *= 1.1;
            }
            else
            {
                _scale /= 1.1;
            }

            DrawGraph();

            // Update the crosshair after zoom
            var mousePosition = Mouse.GetPosition(this);
            UpdateCrosshair(mousePosition);
        }

        #endregion
    }

    /// <summary>
    /// Enumeration for axis display modes.
    /// </summary>
    public enum AxisDisplayMode
    {
        /// <summary>
        /// Axes at the bottom and left.
        /// </summary>
        BottomLeft,

        /// <summary>
        /// Axes centered in the canvas.
        /// </summary>
        Centered
    }
}
