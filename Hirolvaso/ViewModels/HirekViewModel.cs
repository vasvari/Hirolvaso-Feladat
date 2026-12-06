using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hirolvaso.Models;
using Hirolvaso.Repositories;
using System.Collections.ObjectModel;

namespace Hirolvaso.ViewModels
{
    public partial class HirekViewModel : ObservableObject
    {
        private readonly GenericAPIRepository<Blog> repository;
        public ObservableCollection<Hir> Hirek { get; set; }

        public HirekViewModel()
        {
            repository = new GenericAPIRepository<Blog>(OldalTipus.Hirek);
            Hirek = [];
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Hirek.Clear();
            Blog response = await repository.GetValueAsync();
            foreach (Hir hir in response.Items)
            {
                Hirek.Add(hir);
            }
        }

        [RelayCommand]
        private async Task OpenLinkAsync(string url)
        {
            Uri uri = new(url);
            await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
        }
    }
}
