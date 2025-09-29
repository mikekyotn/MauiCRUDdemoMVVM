using MauiCRUDdemoMVVM.ViewModel;

namespace MauiCRUDdemoMVVM
{
    public partial class MainPage : ContentPage
    {      

        public MainPage(MonkeysViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        
    }
}
