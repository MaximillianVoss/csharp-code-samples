using System;
using System.Drawing;
using System.Windows.Forms;

namespace Custom_Controls_WF.Controls
{
    public class LabeledCheckBox : UserControl
    {
        private readonly GroupBox groupBox;
        private readonly CheckBox checkBox;
        private readonly Label errorLabel;

        public string Title
        {
            get => this.groupBox.Text;
            set => this.groupBox.Text = value ?? string.Empty;
        }

        public string CurrentText
        {
            get => this.checkBox.Text;
            set => this.checkBox.Text = value ?? string.Empty;
        }

        public bool Checked
        {
            get => this.checkBox.Checked;
            set => this.checkBox.Checked = value;
        }

        public string Error
        {
            get => this.errorLabel.Text;
            set => this.errorLabel.Text = value ?? string.Empty;
        }

        public bool IsEnabled
        {
            get => this.checkBox.Enabled;
            set => this.checkBox.Enabled = value;
        }

        public Color BackgroundColor
        {
            get => this.BackColor;
            set => this.BackColor = value;
        }

        public event EventHandler CheckedChanged
        {
            add => this.checkBox.CheckedChanged += value;
            remove => this.checkBox.CheckedChanged -= value;
        }

        public LabeledCheckBox()
            : this("Title", string.Empty)
        {
        }

        public LabeledCheckBox(string title, string text, bool isChecked = false, string error = null)
        {
            this.groupBox = new GroupBox();
            this.checkBox = new CheckBox();
            this.errorLabel = new Label();

            this.InitializeComponent();
            this.Title = title;
            this.CurrentText = text;
            this.Checked = isChecked;
            this.Error = error;
        }

        private void InitializeComponent()
        {
            this.groupBox.Dock = DockStyle.Fill;
            this.groupBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);

            this.checkBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.checkBox.AutoSize = false;
            this.checkBox.Location = new Point(8, 20);
            this.checkBox.Size = new Size(160, 24);

            this.errorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.errorLabel.ForeColor = Color.FromArgb(192, 0, 0);
            this.errorLabel.Location = new Point(8, 48);
            this.errorLabel.Size = new Size(160, 20);

            this.groupBox.Controls.Add(this.checkBox);
            this.groupBox.Controls.Add(this.errorLabel);
            this.Controls.Add(this.groupBox);
            this.Size = new Size(180, 76);
        }
    }
}
