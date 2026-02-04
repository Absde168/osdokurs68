using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class FacilityViewModel : ViewModelBase
    {
        private readonly FacilityService _facilityService;

        public FacilityViewModel(FacilityService facilityService)
        {
            _facilityService = facilityService ?? throw new ArgumentNullException(nameof(facilityService));

            Facilities = new ObservableCollection<Facility>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Facility> _facilities;
        public ObservableCollection<Facility> Facilities
        {
            get => _facilities;
            set
            {
                _facilities = value;
                OnPropertyChanged();
            }
        }

        private Facility _selectedFacility = new Facility();
        public Facility SelectedFacility
        {
            get => _selectedFacility;
            set
            {
                _selectedFacility = value;
                OnPropertyChanged();
                ((RelayCommand)UpdateCommand).NotifyCanExecuteChanged();
                ((RelayCommand)DeleteCommand).NotifyCanExecuteChanged();
            }
        }

        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        private async Task LoadAsync()
        {
            try
            {
                var data = await _facilityService.GetAllAsync();
                Facilities.Clear();
                foreach (var item in data)
                {
                    Facilities.Add(item);
                }
                Message = $"Загружено {Facilities.Count} залов.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedFacility != null && !string.IsNullOrWhiteSpace(SelectedFacility.Name);
        }

        private async Task SaveAsync()
        {
            if (SelectedFacility == null) return;

            try
            {
                var success = await _facilityService.AddAsync(SelectedFacility);
                if (success)
                {
                    await LoadAsync();
                    SelectedFacility = new Facility();
                    Message = "Зал добавлен.";
                }
                else
                {
                    Message = "Ошибка добавления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления: {ex.Message}";
            }
        }

        private bool CanUpdate(object obj)
        {
            return SelectedFacility != null && SelectedFacility.FacilityId > 0;
        }

        private async Task UpdateAsync()
        {
            if (SelectedFacility == null) return;

            try
            {
                var success = await _facilityService.UpdateAsync(SelectedFacility);
                if (success)
                {
                    await LoadAsync();
                    Message = "Зал обновлен.";
                }
                else
                {
                    Message = "Ошибка обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления: {ex.Message}";
            }
        }

        private bool CanDelete(object obj)
        {
            return SelectedFacility != null && SelectedFacility.FacilityId > 0;
        }

        private async Task DeleteAsync()
        {
            if (SelectedFacility == null) return;

            try
            {
                var success = await _facilityService.DeleteAsync(SelectedFacility.FacilityId);
                if (success)
                {
                    await LoadAsync();
                    SelectedFacility = new Facility();
                    Message = "Зал удален.";
                }
                else
                {
                    Message = "Ошибка удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления: {ex.Message}";
            }
        }
    }
}