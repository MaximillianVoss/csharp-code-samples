using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// Шаблон элемента пустой страницы задокументирован по адресу http://go.microsoft.com/fwlink/?LinkId=234238

namespace Gorner_Scheme
{
    /// <summary>
    /// Пустая страница, которую можно использовать саму по себе или для перехода внутри фрейма.
    /// </summary>
    public sealed partial class MultiplyPage : Page
    {
        #region Global
        Common commonService = new Common();
        #endregion


        public MultiplyPage()
        {
            this.InitializeComponent();
        }


        #region events
        private void button_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(MainPage));
        }
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            //polynomLabel1.Text = commonService.CreatePolynomStr(listFirst);
            //polynomLabel2.Text = commonService.CreatePolynomStr(listSecond);
        }
        private void textBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string numericStr = numericTextBox.Text;
            try
            {
                polynomLabel1.Text = commonService.CreatePolynomStr(commonService.CreatePolynomMass(numericStr));
            }
            catch (Exception ex)
            {

            }

        }
        #endregion


    }
}
