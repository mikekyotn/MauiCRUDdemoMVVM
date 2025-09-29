using CommunityToolkit.Mvvm.Input;
using MauiCRUDdemoMVVM.Models;
using MauiCRUDdemoMVVM.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiCRUDdemoMVVM.ViewModel
{
    //Viewmodel for Monkeys for main page
    //we want to inhereit from the BaseViewModel so we have the same properties
    public partial class MonkeysViewModel:BaseViewModel
    {
        MonkeyService monkeyService;
        IConnectivity connectivity; //check for internet connection
        IGeolocation geolocation; //geolocation services to know where the monkeys are
        
        //Not making it a observable property because no intention to instantiate it again
        public ObservableCollection<Monkey> Monkeys { get; } = new ObservableCollection<Monkey>();
        public MonkeysViewModel(MonkeyService monkeyService, IConnectivity connectivity, IGeolocation geolocation)
        {
            Title = "Monkey Finder";  //this variable comes from the base class
            this.monkeyService = monkeyService;
            this.connectivity = connectivity;
            this.geolocation = geolocation;            
        }
        
        //Now we want to get the list of monkeys and put them in the observable collection for a button
        
        [RelayCommand]
        async Task GetMonkeysAsync()
        {
            if(IsBusy) return;
            try
            {
                if(connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await Shell.Current.DisplayAlert("No Connectivity", "Please check your internet and try again", "OK");
                    return;
                }
                IsBusy = true; //because will use services to fetch list of monkeys
                var monkeys = await monkeyService.GetMonkeys();
                if (Monkeys.Count !=0)
                {
                    Monkeys.Clear();
                }
                foreach (var monkey in monkeys)
                { 
                    Monkeys.Add(monkey); 
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error!", ex.Message, "OK");
            }
            finally
            { 
                IsBusy = false; 
            }
        }

        //Now we want to write the code to get the closest monkey for the button
        [RelayCommand]
        async Task GetClosestMonkey()
        {
            if (IsBusy || Monkeys.Count == 0) // == 0 means there were no monkey list loaded
            {
                await Shell.Current.DisplayAlert("Alert", "Please wait till monkeys are loaded", "OK");
                return;
            }
            try
            {
                var location = await geolocation.GetLastKnownLocationAsync();
                if (location == null)
                {
                    location = await geolocation.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.Medium,
                        Timeout = TimeSpan.FromSeconds(30)
                    });
                }
                if (location == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Unable to get location", "OK");
                    return;
                }
                var first = Monkeys.OrderBy(m => location.CalculateDistance(m.Latitude, m.Longitude, DistanceUnits.Miles)).FirstOrDefault();
                if (first != null)
                {
                    await Shell.Current.DisplayAlert("Closest Monkey", $"{first.Name} is located at {first.Location}", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error!", ex.Message, "OK");
            }
        }

        //Need to go to the details page when you select a certain monkey; need details page first
        [RelayCommand]
        async Task GoToDetailsAsync(Monkey monkey)
        {
            if (monkey == null) return;
            await Shell.Current.GoToAsync(nameof(DetailsPage), true, new Dictionary<string, object>
            {
                {"Monkey", monkey }
            });
        }
    }
}
