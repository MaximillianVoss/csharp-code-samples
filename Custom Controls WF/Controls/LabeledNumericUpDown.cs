using System;
using System.Drawing;
using System.Windows.Forms;

namespace Custom_Controls_WF.Controls
{
    public class LabeledNumericUpDown : UserControl
    {
        private readonly GroupBox groupBox;
        private readonly NumericUpDown numericUpDown;
        private readonly Label errorLabel;

        public string Title
        {
            get => this.groupBox.Text;
            set => this.groupBox.Text = value ?? string.Empty;
        }

        public decimal Value
        {
            get => this.numericUpDown.Value;
            set => this.numericUpDown.Value = value;
        }

        public decimal Minimum
        {
            get => this.numericUpDown.Minimum;
            set => this.numericUpDown.Minimum = value;
        }

        public decimal Maximum
        {
            get => this.numericUpDown.Maximum;
            set => this.numericUpDown.Maximum = value;
        }

        public decimal Increment
        {
            get => this.numericUpDown.Increment;
            set => this.numericUpDown.Increment = value;
        }

        public int DecimalPlaces
        {
            get => this.numericUpDown.DecimalPlaces;
            set => this.numericUpDown.DecimalPlaces = value;
        }

        public string Error
        {
            get => this.errorLabel.Text;
            set => this.errorLabel.Text = value ?? string.Empty;
        }

        public bool IsEnabled
        {
            get => this.numericUpDown.Enabled;
            set => this.numericUpDown.Enabled = value;
        }

        public Color BackgroundColor
        {
            get => this.BackColor;
            set => this.BackColor = value;
        }

        public event EventHandler ValueChanged
        {
            add => this.numericUpDown.ValueChanged += value;
            remove => this.numericUpDown.ValueChanged -= value;
        }

        public LabeledNumericUpDown()
            : this("Title", 0)
        {
        }

        public LabeledNumericUpDown(string title, decimal value, decimal minimum = 0, decimal maximum = 100, string error = null)
        {
            this.groupBox = new GroupBox();
            this.numericUpDown = new NumericUpDown();
            this.errorLabel = new Label();

            this.InitializeComponent();
            this.Title = title;
            this.Minimum = minimum;
            this.Maximum = maximum;
            this.Value = value;
            this.Error = error;
        }

        private void InitializeComponent()
        {
            this.groupBox.Dock = DockStyle.Fill;
            this.groupBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);

            this.numericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.numericUpDown.Location = new Point(8, 20);
            this.numericUpDown.Size = new Size(124, 25);

            this.errorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.errorLabel.ForeColor = Color.FromArgb(192, 0, 0);
            this.errorLabel.Location = new Point(8, 50);
            this.errorLabel.Size = new Size(124, 20);

            this.groupBox.Controls.Add(this.numericUpDown);
            this.groupBox.Controls.Add(this.errorLabel);
            this.Controls.Add(this.groupBox);
            this.Size = new Size(144, 78);
        }
    }
}
