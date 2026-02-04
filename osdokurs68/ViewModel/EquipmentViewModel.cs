using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class EquipmentViewModel : ViewModelBase
    {
        private readonly EquipmentService _equipmentService;

        public EquipmentViewModel(EquipmentService equipmentService)
        {
            _equipmentService = equipmentService ?? throw new ArgumentNullException(nameof(equipmentService));

            Equipment = new ObservableCollection<Equipment>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Equipment> _equipment;
        public ObservableCollection<Equipment> Equipment
        {
            get => _equipment;
            set
            {
                _equipment = value;
                OnPropertyChanged();
            }
        }

        private Equipment _selectedEquipment = new Equipment();
        public Equipment SelectedEquipment
        {
            get => _selectedEquipment;
            set
            {
                _selectedEquipment = value;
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
                var data = await _equipmentService.GetAllAsync();
                Equipment.Clear();
                foreach (var item in data)
                {
                    Equipment.Add(item);
                }
                Message = $"Загружено {Equipment.Count} единиц оборудования.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedEquipment != null && !string.IsNullOrWhiteSpace(SelectedEquipment.EquipmentName);
        }

        private async Task SaveAsync()
        {
            if (SelectedEquipment == null) return;

            try
            {
                var success = await _equipmentService.AddAsync(SelectedEquipment);
                if (success)
                {
                    await LoadAsync();
                    SelectedEquipment = new Equipment();
                    Message = "Оборудование добавлено.";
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
            return SelectedEquipment != null && SelectedEquipment.EquipmentId > 0; // PK
        }

        private async Task UpdateAsync()
        {
            if (SelectedEquipment == null) return;

            try
            {
                var success = await _equipmentService.UpdateAsync(SelectedEquipment);
                if (success)
                {
                    await LoadAsync();
                    Message = "Оборудование обновлено.";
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
            return SelectedEquipment != null && SelectedEquipment.EquipmentId > 0; // PK
        }

        private async Task DeleteAsync()
        {
            if (SelectedEquipment == null) return;

            try
            {
                var success = await _equipmentService.DeleteAsync(SelectedEquipment.EquipmentId);
                if (success)
                {
                    await LoadAsync();
                    SelectedEquipment = new Equipment();
                    Message = "Оборудование удалено.";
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