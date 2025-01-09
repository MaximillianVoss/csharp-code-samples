using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CustomControlsWPF
{
    /// <summary>
    /// Custom control for drawing graphs with multiple lines and optional grid.
    /// </summary>
    public class GraphCanvas : Canvas
    {
        #region Fields

        /// <summary>
        /// Stores the colors of the lines.
        /// </summary>
        private List<Brush> _lineColors = new List<Brush>();

        #endregion

        #region Dependency Properties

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

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="GraphCanvas"/> class.
        /// </summary>
        public GraphCanvas()
        {
            this.SizeChanged += (s, e) => DrawGraph();
        }

        #endregion

        #region Methods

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
        /// Draws the graph based on the current Lines and other settings.
        /// </summary>
        private void DrawGraph()
        {
            this.Children.Clear();

            double canvasWidth = this.ActualWidth;
            double canvasHeight = this.ActualHeight;

            // Ensure the canvas has valid size and data
            if (canvasWidth == 0 || canvasHeight == 0 || Lines == null || !Lines.Any())
                return;

            // Filter out empty or null lines
            var validLines = Lines.Where(line => line != null && line.Any()).ToList();
            if (!validLines.Any())
                return;

            // Ensure colors are generated for all lines
            var random = new Random();
            while (_lineColors.Count < validLines.Count)
            {
                _lineColors.Add(new SolidColorBrush(
                    Color.FromRgb(
                        (byte)random.Next(0, 256),
                        (byte)random.Next(0, 256),
                        (byte)random.Next(0, 256))));
            }

            // Find maximum X and Y values
            double maxX = validLines.SelectMany(line => line).Max(p => p.X);
            double maxY = validLines.SelectMany(line => line).Max(p => p.Y);

            // Avoid division by zero
            if (maxX == 0 || maxY == 0)
                return;

            double scaleX = canvasWidth / maxX;
            double scaleY = canvasHeight / maxY;

            // Draw the grid if enabled
            if (ShowGrid)
            {
                DrawGrid(canvasWidth, canvasHeight, scaleX, scaleY);
            }

            // Draw each line
            for (int i = 0; i < validLines.Count; i++)
            {
                var line = validLines[i];
                var color = _lineColors[i];

                var polyline = new Polyline
                {
                    Stroke = color,
                    StrokeThickness = LineThickness
                };

                foreach (var point in line)
                {
                    double x = point.X * scaleX;
                    double y = canvasHeight - point.Y * scaleY;
                    polyline.Points.Add(new System.Windows.Point(x, y));

                    // Draw the point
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
        }

        /// <summary>
        /// Draws the grid and ticks on the canvas.
        /// </summary>
        /// <param name="canvasWidth">The width of the canvas.</param>
        /// <param name="canvasHeight">The height of the canvas.</param>
        /// <param name="scaleX">The horizontal scaling factor.</param>
        /// <param name="scaleY">The vertical scaling factor.</param>
        private void DrawGrid(double canvasWidth, double canvasHeight, double scaleX, double scaleY)
        {
            double stepX = canvasWidth / 10;
            double stepY = canvasHeight / 10;

            for (double x = 0; x <= canvasWidth; x += stepX)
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
            }

            for (double y = 0; y <= canvasHeight; y += stepY)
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
            }

            if (ShowTicks)
            {
                for (double x = 0; x <= canvasWidth; x += stepX)
                {
                    var tick = new Line
                    {
                        X1 = x,
                        Y1 = canvasHeight - 5,
                        X2 = x,
                        Y2 = canvasHeight + 5,
                        Stroke = Brushes.Black,
                        StrokeThickness = 1
                    };
                    this.Children.Add(tick);
                }

                for (double y = 0; y <= canvasHeight; y += stepY)
                {
                    var tick = new Line
                    {
                        X1 = -5,
                        Y1 = y,
                        X2 = 5,
                        Y2 = y,
                        Stroke = Brushes.Black,
                        StrokeThickness = 1
                    };
                    this.Children.Add(tick);
                }
            }
        }

        #endregion
    }
}
