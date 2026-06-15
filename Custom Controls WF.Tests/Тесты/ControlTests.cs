using Custom_Controls_WF;
using Custom_Controls_WF.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Custom_Controls_WF.Tests.Tests
{
    [TestClass]
    public class ControlTests
    {
        [TestMethod]
        public void LabeledTextBox_ValidatesTextByRegex()
        {
            RunInSta(() =>
            {
                using (var control = new LabeledTextBox("Code", "abc"))
                {
                    control.ValidationText = "Only digits";
                    control.RegEx = "^[0-9]+$";

                    Assert.IsFalse(control.IsValid);
                    Assert.AreEqual("Only digits", control.Error);

                    control.CurrentText = "123";

                    Assert.IsTrue(control.IsValid);
                    Assert.AreEqual(string.Empty, control.Error);
                }
            });
        }

        [TestMethod]
        public void LabeledComboBox_ReplacesItemsAndSelectsValue()
        {
            RunInSta(() =>
            {
                using (var control = new LabeledComboBox("Items"))
                {
                    control.Items = new System.Collections.Generic.List<string> { "A", "B" };
                    control.Items = new System.Collections.Generic.List<string> { "C" };
                    control.SelectedIndex = 0;

                    Assert.AreEqual(1, control.Items.Count);
                    Assert.AreEqual("C", control.SelectedItem);
                }
            });
        }

        [TestMethod]
        public void LabeledCheckBox_StoresCheckedState()
        {
            RunInSta(() =>
            {
                using (var control = new LabeledCheckBox("Flag", "Enabled", isChecked: true))
                {
                    Assert.AreEqual("Flag", control.Title);
                    Assert.AreEqual("Enabled", control.CurrentText);
                    Assert.IsTrue(control.Checked);
                }
            });
        }

        [TestMethod]
        public void LabeledDateTimePicker_StoresValueAndFormat()
        {
            RunInSta(() =>
            {
                var value = new DateTime(2026, 6, 16);
                using (var control = new LabeledDateTimePicker("Date", value))
                {
                    control.Format = DateTimePickerFormat.Custom;
                    control.CustomFormat = "yyyy-MM-dd";

                    Assert.AreEqual(value.Date, control.Value.Date);
                    Assert.AreEqual(DateTimePickerFormat.Custom, control.Format);
                    Assert.AreEqual("yyyy-MM-dd", control.CustomFormat);
                }
            });
        }

        [TestMethod]
        public void LabeledNumericUpDown_StoresNumericSettings()
        {
            RunInSta(() =>
            {
                using (var control = new LabeledNumericUpDown("Amount", 10, minimum: 0, maximum: 20))
                {
                    control.DecimalPlaces = 2;
                    control.Increment = 0.5m;

                    Assert.AreEqual(10m, control.Value);
                    Assert.AreEqual(20m, control.Maximum);
                    Assert.AreEqual(2, control.DecimalPlaces);
                    Assert.AreEqual(0.5m, control.Increment);
                }
            });
        }

        [TestMethod]
        public void LabeledPasswordTextBox_ValidatesTextAndHidesInput()
        {
            RunInSta(() =>
            {
                using (var control = new LabeledPasswordTextBox("Password", "short"))
                {
                    control.ValidationText = "Minimum length is 6";
                    control.RegEx = "^.{6,}$";

                    Assert.IsTrue(control.UseSystemPasswordChar);
                    Assert.IsFalse(control.IsValid);
                    Assert.AreEqual("Minimum length is 6", control.Error);

                    control.CurrentText = "longer";

                    Assert.IsTrue(control.IsValid);
                    Assert.AreEqual(string.Empty, control.Error);
                }
            });
        }

        [TestMethod]
        public void TextProgressBar_DrawsToBitmap()
        {
            RunInSta(() =>
            {
                using (var control = new TextProgressBar())
                using (var bitmap = new Bitmap(160, 24))
                {
                    control.Size = bitmap.Size;
                    control.Minimum = 10;
                    control.Maximum = 20;
                    control.Value = 15;
                    control.VisualMode = ProgressBarDisplayMode.TextAndPercentage;
                    control.CustomText = "Done";

                    control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

                    Assert.AreEqual(Color.LightGreen.ToArgb(), control.ProgressColor.ToArgb());
                }
            });
        }

        [TestMethod]
        public void Plot_ClampsScaleAndUpdatesCoordinates()
        {
            RunInSta(() =>
            {
                using (var control = new Plot())
                {
                    control.PlotScale = 0;
                    control.UpdateCoordinates(12, 34);

                    Assert.AreEqual(1, control.PlotScale);
                    Assert.AreEqual(12, control.MouseX);
                    Assert.AreEqual(34, control.MouseY);
                }
            });
        }

        private static void RunInSta(Action action)
        {
            Exception exception = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    exception = ex;
                }
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            if (exception != null)
            {
                throw exception;
            }
        }
    }
}
