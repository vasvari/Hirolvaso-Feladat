using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hirolvaso.Models;
using Hirolvaso.Repositories;

namespace Hirolvaso.ViewModels
{
    public partial class HatterkepViewModel : ObservableObject
    {
        private readonly GenericAPIRepository<Hatterkep> repository;

        public HatterkepViewModel()
        {
            repository = new GenericAPIRepository<Hatterkep>(OldalTipus.Hatterkep);
            _= LoadDataAsync();
        }

        [ObservableProperty]
        public partial string? ImageLink { get; set; }

        [ObservableProperty]
        public partial string? Copyright { get; set; }

        [ObservableProperty]
        public partial string? QuizLink { get; set; }

        [RelayCommand]
        private async Task OpenQuizAsync()
        {
            if (string.IsNullOrEmpty(QuizLink)) return;
            await Launcher.OpenAsync(Kep.URL_BASE + QuizLink);
        }

        private async Task LoadDataAsync()
        {
            Hatterkep model = await repository.GetValueAsync();
            Kep? kep = model.Images.FirstOrDefault();
            if (kep == null) return;
    
            if (DeviceInfo.Current.Idiom == DeviceIdiom.Desktop)
            {
                ImageLink = Kep.URL_BASE + kep.UrlBase + Kep.DESKTOP_RESOLUTION;
            }
            // Ha mobilon nyitják meg
            else if (DeviceInfo.Current.Idiom == DeviceIdiom.Phone)
            {
                ImageLink = Kep.URL_BASE + kep.UrlBase + Kep.MOBILE_RESOLUTION;
            }
            // string resolution = $"_{DeviceDisplay.Current.MainDisplayInfo.Width}x{DeviceDisplay.Current.MainDisplayInfo.Height}.jpg";
            // ImageLink = URL_BASE + kep.Urlbase + resolution;
            Copyright = kep.Copyright;
            QuizLink = kep.Quiz;
        }
    }
}
