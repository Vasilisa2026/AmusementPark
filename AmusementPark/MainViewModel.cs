using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace AmusementPark
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<VisitWithDetails> Visits { get; } = new ObservableCollection<VisitWithDetails>();

        private List<VisitWithDetails> _allVisits = new List<VisitWithDetails>();

        private int _currentPage = 1;
        private int _pageSize = 10;

        private int _totalPages;
        public int TotalPages
        {
            get => _totalPages;
            set
            {
                _totalPages = value;
                OnPropertyChanged(); 
            }
        }
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage != value && value >= 1)
                {
                    _currentPage = value;
                    OnPropertyChanged();
                    UpdateDisplayedVisits();
                }
            }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                _ = LoadVisitsAsync();
            }
        }
       
        private int? _visitCountForSelected;
        public int? VisitCountForSelected
        {
            get => _visitCountForSelected;
            set { _visitCountForSelected = value; OnPropertyChanged(); }
        }

        public RelayCommand NextPageCommand { get; }
        public RelayCommand PrevPageCommand { get; }
        public RelayCommand AddVisit { get; }
        public RelayCommand EditVisit { get; }
        public RelayCommand DeleteVisit { get; }


        private VisitWithDetails? _selectedVisit;
        public VisitWithDetails? SelectedVisit
        {
            get => _selectedVisit;
            set
            {
                _selectedVisit = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
                _ = UpdateVisitCountAsync();
            }
        }

        private bool CanGoNext => (_currentPage * _pageSize) < _allVisits.Count;

        public MainViewModel()
        {
            NextPageCommand = new RelayCommand((o) => CurrentPage++, (o) => CanGoNext);
            PrevPageCommand = new RelayCommand((o) => CurrentPage--, (o) => CurrentPage > 1);

            AddVisit = new RelayCommand(async (o) =>
            {
                var newVisit = new VisitWithDetails();
                var addWnd = new EditVisitWindow(newVisit);
                addWnd.ShowDialog();
                if (addWnd.ResultOk)
                {
                    await LoadVisitsAsync();
                }
            });

            EditVisit = new RelayCommand(async (o) =>
            {
                if (SelectedVisit != null)
                {
                    var editWnd = new EditVisitWindow(SelectedVisit);
                    editWnd.ShowDialog();
                    if (editWnd.ResultOk)
                    {
                        await LoadVisitsAsync();
                    }
                }
            }, (o) => SelectedVisit != null);

            DeleteVisit = new RelayCommand(async _ =>
            {
                if (SelectedVisit == null) return;
                
                var result = MessageBox.Show(
                    $"Удалить запись #{SelectedVisit.Id} ({SelectedVisit.VisitorName})?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    await DbHelper.DeleteVisitByIdAsync(SelectedVisit.Id);
                    await LoadVisitsAsync(); 
                }
            }, _ => SelectedVisit != null);

             _ = LoadVisitsAsync();
        }

        public async Task LoadVisitsAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_searchText))
                {
                    _allVisits = await DbHelper.GetVisitsAsync();
                }
                else
                {
                    _allVisits = await DbHelper.SearchVisitsAsync(_searchText);
                }

                _currentPage = 1;
                TotalPages = Math.Max(1, (int)Math.Ceiling(_allVisits.Count / (double)_pageSize));

                UpdateDisplayedVisits();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateDisplayedVisits()
        {
            var pageVisits = _allVisits
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            Visits.Clear();
            foreach (var visit in pageVisits)
            {
                Visits.Add(visit);
            }
        }
        private async Task UpdateVisitCountAsync()
        {
            if (SelectedVisit?.VisitorId > 0)
            {
                VisitCountForSelected = await DbHelper.GetVisitCountForVisitorAsync(SelectedVisit.VisitorId);
            }
            else
            {
                VisitCountForSelected = null;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
