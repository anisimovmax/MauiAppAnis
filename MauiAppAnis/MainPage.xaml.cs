using MauiAppAnis;

namespace MauiAppAnis
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            BindingContext = new CounterViewModel();
        }
    }
}
