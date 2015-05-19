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
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        #region Global
        List<float> polynomArray = new List<float>();
        Middle_Method middleService = new Middle_Method();
        Common polynomService = new Common();
        Gorner GornerService = new Gorner();
        #endregion

        #region methods
        private string FindSign(List<float> array, double value)
        {
            string result = "";
           if(middleService.GenerateFunction(array, value) >0)
            {
                result = "+";
            }
           else
            {
                result = "-";
            }
            return result;
        }
        #endregion

        #region events
        private void startTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                double start = Convert.ToDouble(startTextBox.Text);
                signStartTxt.Text = FindSign(new List<float> { 4, 9, 2 }, start);
            }
            catch (Exception ex)
            {

            }


        }
        private void endTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                double end = Convert.ToDouble(endTextBox.Text);
                signEndTxt.Text = FindSign(new List<float> { 4, 9, 2 }, end);
            }
            catch (Exception ex)
            {

            }

        }
        private void PolynomLevel_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                int polynomLevel = Convert.ToInt32(PolynomLevel.Text);
                List<float> divider = polynomService.CreatePolynomMass(1);
                divider[0] = 1;
                polynomArray = polynomService.CreatePolynomMass(polynomLevel);
                prevPolynomView.Text = polynomService.CreatePolynomStr(polynomArray);
                List<float> resultArray = GornerService.GornerMeth(polynomArray, divider);
                polynomView.Text = String.Format("({0}){1}", polynomService.CreatePolynomStr(divider), polynomService.CreatePolynomResult(resultArray));
                double root = middleService.GenerateFunction(polynomArray, 2);
            }
            catch (Exception ex)
            {
                polynomView.Text = ex.Message;
                prevPolynomView.Text = string.Empty;
            }
        }
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(MultiplyPage));
        }
        private void button_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                double accuracy = Convert.ToDouble(accTextBox.Text);
                double start = Convert.ToDouble(startTextBox.Text);
                double end = Convert.ToDouble(endTextBox.Text);
                rootTextBlock.Text = middleService.FindRoot(new List<float> { 4, 9, 2 }, start, end, accuracy);
            }
            catch (Exception ex)
            {
                polynomView.Text = ex.Message;
            }
        }
        #endregion


    }
}
