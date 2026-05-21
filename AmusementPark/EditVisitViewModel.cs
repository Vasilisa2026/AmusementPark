using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;

namespace AmusementPark
{
    public class EditVisitViewModel : INotifyPropertyChanged
    {
        public Visit Visit { get; init; }
        public ObservableCollection<Visitor> Visitors { get; } = new();
        public ObservableCollection<Attraction> Attractions { get; } = new();

        private string _visitorInput = "";
        public string VisitorInput
        {
            get => _visitorInput;
            set { _visitorInput = value; OnPropertyChanged(); }
        }

        private string _attractionInput = "";
        public string AttractionInput
        {
            get => _attractionInput;
            set { _attractionInput = value; OnPropertyChanged(); }
        }

        public int VisitorAge { get; set; } = 18;
        public decimal AttractionPrice { get; set; } = 100;

        public RelayCommand CancelCommand { get; init; }
        public RelayCommand SaveCommand { get; init; }
        public string SaveButtonText => Visit.Id == 0 ? "Добавить" : "Изменить";

        public EditVisitViewModel(VisitWithDetails data)
        {
            Visit = new Visit()
            {
                Id = data.Id,
                VisitorId = data.VisitorId,
                AttractionId = data.AttractionId,
                VisitDate = data.VisitDate
            };

            VisitorInput = data.VisitorName;
            AttractionInput = data.AttractionName;
            VisitorAge = data.VisitorAge;
            AttractionPrice = data.AttractionPrice;

            _ = LoadListsAsync();
            CancelCommand = new RelayCommand(_ => { });
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
        }

        public async Task<bool> SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(VisitorInput) || string.IsNullOrWhiteSpace(AttractionInput))
            {
                MessageBox.Show("Заполните поля посетителя и аттракциона!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            try
            {
                Visit.VisitorId = await DbHelper.GetOrCreateVisitorIdAsync(VisitorInput, VisitorAge);
                Visit.AttractionId = await DbHelper.GetOrCreateAttractionIdAsync(AttractionInput, AttractionPrice);

                if (Visit.Id == 0)
                    await DbHelper.AddVisitAsync(Visit);
                else
                    await DbHelper.EditVisitAsync(Visit);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private async Task LoadListsAsync()
        {
            var v = await DbHelper.GetVisitorsAsync();
            Visitors.Clear(); foreach (var x in v) Visitors.Add(x);

            var a = await DbHelper.GetAttractionsAsync();
            Attractions.Clear(); foreach (var x in a) Attractions.Add(x);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
