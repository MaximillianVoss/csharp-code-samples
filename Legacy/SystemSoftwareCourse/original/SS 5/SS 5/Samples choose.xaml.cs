using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

namespace SS_5
{
    /// <summary>
    /// Пустая страница, которую можно использовать саму по себе или для перехода внутри фрейма.
    /// </summary>
    public sealed partial class Samples_choose : Page
    {
        public Samples_choose()
        {
            this.InitializeComponent();
            bottomAppBar.IsOpen = true;
            this.NavigationCacheMode = NavigationCacheMode.Enabled;

            foreach (string Item in MainSettings.Samples)
            {
                ListView1.Items.Add(Item);
            }
        }

        /// <summary>
        /// Вызывается перед отображением этой страницы во фрейме.
        /// </summary>
        /// <param name="e">Данные о событиях, описывающие, каким образом была достигнута эта страница.  Свойство Parameter
        /// обычно используется для настройки страницы.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (ListView1.SelectedItem != null)
            {
                MainSettings.Selected_Item = "";
                MainSettings.Selected_Item = ListView1.SelectedItem.ToString();
            }
            this.Frame.Navigate(typeof(MainPage));
            
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (TopAppBar.IsOpen == false)
            {
                TopAppBar.IsOpen = true;
            }
            else
            {
                TopAppBar.IsOpen = false;
            }
        }

        private void RichEditBox_TextChanged(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {            
            TopAppBar.IsOpen = false;
            MainSettings.Selected_Item = "";
            RichEditBox.Document.GetText(Windows.UI.Text.TextGetOptions.None, out MainSettings.Selected_Item);
            if (MainSettings.Selected_Item != "" && MainSettings.Selected_Item!="\r" && ListView1.SelectedItem==null)
            {                
                ListView1.Items.Add(MainSettings.Selected_Item);
            }
            else if (ListView1.SelectedItem != null)
            {
                ListView1.Items.Remove(ListView1.SelectedItem);
                ListView1.Items.Add(MainSettings.Selected_Item);
            }
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            TopAppBar.IsOpen = false;
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            ListView1.Items.Remove(ListView1.SelectedItem);
        }

        private void ListView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListView1.SelectedItem != null)
            {
                RichEditBox.Document.SetText(Windows.UI.Text.TextSetOptions.None, ListView1.SelectedItem.ToString());
            }
            else
            {
                RichEditBox.Document.SetText(Windows.UI.Text.TextSetOptions.None, "");
            }
        }
    }
}
