using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Custom_Controls_WF.Controls
{
    public class LabeledPasswordTextBox : UserControl
    {
        private readonly GroupBox groupBox;
        private readonly TextBox textBox;
        private readonly Label errorLabel;
        private string regex;
        private string validationText;

        public string Title
        {
            get => this.groupBox.Text;
            set => this.groupBox.Text = value ?? string.Empty;
        }

        public string CurrentText
        {
            get => this.textBox.Text;
            set
            {
                this.textBox.Text = value ?? string.Empty;
                this.ValidateValue();
            }
        }

        public bool UseSystemPasswordChar
        {
            get => this.textBox.UseSystemPasswordChar;
            set => this.textBox.UseSystemPasswordChar = value;
        }

        public char PasswordChar
        {
            get => this.textBox.PasswordChar;
            set => this.textBox.PasswordChar = value;
        }

        public string ValidationText
        {
            get => this.validationText;
            set
            {
                this.validationText = value;
                this.ValidateValue();
            }
        }

        public string Error
        {
            get => this.errorLabel.Text;
            set => this.errorLabel.Text = value ?? string.Empty;
        }

        public string RegEx
        {
            get => this.regex;
            set
            {
                this.regex = value;
                this.ValidateValue();
            }
        }

        public bool IsValid
        {
            get
            {
                if (string.IsNullOrEmpty(this.RegEx))
                {
                    return true;
                }

                return Regex.IsMatch(this.CurrentText ?? string.Empty, this.RegEx);
            }
        }

        public bool IsEnabled
        {
            get => this.textBox.Enabled;
            set => this.textBox.Enabled = value;
        }

        public Color BackgroundColor
        {
            get => this.BackColor;
            set => this.BackColor = value;
        }

        public event EventHandler CurrentTextChanged
        {
            add => this.textBox.TextChanged += value;
            remove => this.textBox.TextChanged -= value;
        }

        public LabeledPasswordTextBox()
            : this("Title", string.Empty)
        {
        }

        public LabeledPasswordTextBox(string title, string text, string error = null)
        {
            this.groupBox = new GroupBox();
            this.textBox = new TextBox();
            this.errorLabel = new Label();

            this.InitializeComponent();
            this.Title = title;
            this.CurrentText = text;
            this.Error = error;
        }

        private void InitializeComponent()
        {
            this.groupBox.Dock = DockStyle.Fill;
            this.groupBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);

            this.textBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.textBox.Location = new Point(8, 20);
            this.textBox.Size = new Size(144, 25);
            this.textBox.UseSystemPasswordChar = true;
            this.textBox.TextChanged += (sender, args) => this.ValidateValue();

            this.errorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.errorLabel.ForeColor = Color.FromArgb(192, 0, 0);
            this.errorLabel.Location = new Point(8, 50);
            this.errorLabel.Size = new Size(144, 20);

            this.groupBox.Controls.Add(this.textBox);
            this.groupBox.Controls.Add(this.errorLabel);
            this.Controls.Add(this.groupBox);
            this.Size = new Size(164, 78);
        }

        private void ValidateValue()
        {
            this.Error = !this.IsValid && this.ValidationText != null
                ? this.ValidationText
                : string.Empty;
        }
    }
}
