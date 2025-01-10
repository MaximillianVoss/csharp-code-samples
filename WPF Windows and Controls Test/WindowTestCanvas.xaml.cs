using System;
using System.Collections.Generic;
using System.Windows;

namespace WPF_Windows_and_Controls_Test
{
    public partial class WindowTestCanvas : Window
    {
        public WindowTestCanvas()
        {
            InitializeComponent();

            var lines = new List<List<Point>>
    {
        new List<Point>
        {
            new Point(0, 0),
            new Point(1, 1),
            new Point(1.5, 1.5),
            new Point(2, 4),
            new Point(3, 9)
        },
        new List<Point>
        {
            new Point(0, 10),
            new Point(1, 8),
            new Point(2, 6),
            new Point(3, 4)
        }
    };

            TestGraphCanvas.Lines = lines;
        }

    }
}
