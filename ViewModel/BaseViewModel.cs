using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiCRUDdemoMVVM.ViewModel
{
    public partial class BaseViewModel:ObservableObject
    {
        [ObservableProperty] //creates the public observable properties with capital letters for title
        string title;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))] // will tell IsNotBusy when isBusy changes
        bool isBusy;

        public bool IsNotBusy => !isBusy;
        public BaseViewModel()
        {
            
        }
    }
}
