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
using Windows.UI.Popups;

// Шаблон элемента пустой страницы задокументирован по адресу http://go.microsoft.com/fwlink/?LinkId=234238

namespace New_Beginning
{
    /// <summary>
    /// Пустая страница, которую можно использовать саму по себе или для перехода внутри фрейма.
    /// </summary>
    public sealed partial class Code_optimisation : Page
    {
        public Code_optimisation()
        {
            this.InitializeComponent();
            this.NavigationCacheMode = Windows.UI.Xaml.Navigation.NavigationCacheMode.Enabled;
            //List_Update(Temp.Optimisation, 1); 
            //Message();
            Timer_SetUp();
        }

        private async void Message()
        {
            var dlg = new MessageDialog("Hello World!", "Заголовок");
            dlg.Commands.Add(new UICommand("Команда 1",
            new UICommandInvokedHandler((args) =>
            {
                // Обработчик команды
            })));
            dlg.Commands.Add(new UICommand("Команда 2"));
            dlg.Commands.Add(new UICommand("Команда 3") { Id = 3 });
            dlg.DefaultCommandIndex = 1;
            dlg.CancelCommandIndex = 2;
            var command = await dlg.ShowAsync();
        }

        /// <summary>
        /// Вызывается перед отображением этой страницы во фрейме.
        /// </summary>
        /// <param name="e">Данные о событиях, описывающие, каким образом была достигнута эта страница.  Свойство Parameter
        /// обычно используется для настройки страницы.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {

        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(MainPage));
        }
        private void List_Update(string[] Array, int Number_of_list_view)
        {
            switch (Number_of_list_view)
            {
                case 1:
                    //ListView1.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null && Item != "\r")
                        {
                            //ListView1.Items.Add(Item);
                        }
                    }
                    break;
                case 2:
                    //ListView2.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            //ListView2.Items.Add(Item);
                        }
                    }
                    break;
                case 3:
                    //ListView3.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            //ListView3.Items.Add(Item);
                        }
                    }
                    break;
                case 4:
                    //ListView4.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            //ListView4.Items.Add(Item);
                        }
                    }
                    break;
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
        }  
          
        DispatcherTimer Timer;
        private void Timer_SetUp()
        {
            Timer = new DispatcherTimer();
            Timer.Tick += Timer_Tick;
            Timer.Interval = new TimeSpan(0, 0, 1);
            Timer.Start();          
        }

        void Timer_Tick(object sender, object e)
        {
            if (Temp.Should_Refresh == true)
            {
                opMain.Source = Temp.OptimisationGroup;
                gvZoomedOut.ItemsSource = opMain.View.CollectionGroups;
                Temp.Should_Refresh = false;
            }

        }
    }
}
