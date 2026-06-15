using System;
using System.Drawing;
using System.Windows.Forms;

namespace Custom_Controls_WF.Controls
{
    public class LabeledDateTimePicker : UserControl
    {
        private readonly GroupBox groupBox;
        private readonly DateTimePicker dateTimePicker;
        private readonly Label errorLabel;

        public string Title
        {
            get => this.groupBox.Text;
            set => this.groupBox.Text = value ?? string.Empty;
        }

        public DateTime Value
        {
            get => this.dateTimePicker.Value;
            set => this.dateTimePicker.Value = value;
        }

        public DateTime MinDate
        {
            get => this.dateTimePicker.MinDate;
            set => this.dateTimePicker.MinDate = value;
        }

        public DateTime MaxDate
        {
            get => this.dateTimePicker.MaxDate;
            set => this.dateTimePicker.MaxDate = value;
        }

        public DateTimePickerFormat Format
        {
            get => this.dateTimePicker.Format;
            set => this.dateTimePicker.Format = value;
        }

        public string CustomFormat
        {
            get => this.dateTimePicker.CustomFormat;
            set => this.dateTimePicker.CustomFormat = value ?? string.Empty;
        }

        public string Error
        {
            get => this.errorLabel.Text;
            set => this.errorLabel.Text = value ?? string.Empty;
        }

        public bool IsEnabled
        {
            get => this.dateTimePicker.Enabled;
            set => this.dateTimePicker.Enabled = value;
        }

        public Color BackgroundColor
        {
            get => this.BackColor;
            set => this.BackColor = value;
        }

        public event EventHandler ValueChanged
        {
            add => this.dateTimePicker.ValueChanged += value;
            remove => this.dateTimePicker.ValueChanged -= value;
        }

        public LabeledDateTimePicker()
            : this("Title", DateTime.Today)
        {
        }

        public LabeledDateTimePicker(string title, DateTime value, string error = null)
        {
            this.groupBox = new GroupBox();
            this.dateTimePicker = new DateTimePicker();
            this.errorLabel = new Label();

            this.InitializeComponent();
            this.Title = title;
            this.Value = value;
            this.Error = error;
        }

        private void InitializeComponent()
        {
            this.groupBox.Dock = DockStyle.Fill;
            this.groupBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);

            this.dateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dateTimePicker.Location = new Point(8, 20);
            this.dateTimePicker.Size = new Size(164, 25);

            this.errorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.errorLabel.ForeColor = Color.FromArgb(192, 0, 0);
            this.errorLabel.Location = new Point(8, 50);
            this.errorLabel.Size = new Size(164, 20);

            this.groupBox.Controls.Add(this.dateTimePicker);
            this.groupBox.Controls.Add(this.errorLabel);
            this.Controls.Add(this.groupBox);
            this.Size = new Size(184, 78);
        }
    }
}
