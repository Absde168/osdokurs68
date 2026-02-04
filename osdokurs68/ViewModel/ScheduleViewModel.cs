using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class ScheduleViewModel : ViewModelBase
    {
        private readonly ScheduleService _scheduleService;

        public ScheduleViewModel(ScheduleService scheduleService)
        {
            _scheduleService = scheduleService ?? throw new ArgumentNullException(nameof(scheduleService));

            Schedules = new ObservableCollection<Schedule>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Schedule> _schedules;
        public ObservableCollection<Schedule> Schedules
        {
            get => _schedules;
            set
            {
                _schedules = value;
                OnPropertyChanged();
            }
        }

        private Schedule _selectedSchedule = new Schedule();
        public Schedule SelectedSchedule
        {
            get => _selectedSchedule;
            set
            {
                _selectedSchedule = value;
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
                var data = await _scheduleService.GetAllAsync();
                Schedules.Clear();
                foreach (var item in data)
                {
                    Schedules.Add(item);
                }
                Message = $"Загружено {Schedules.Count} записей расписания.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedSchedule != null && SelectedSchedule.ScheduleId > 0; // Пример: PK - число
        }

        private async Task SaveAsync()
        {
            if (SelectedSchedule == null) return;

            try
            {
                var success = await _scheduleService.AddAsync(SelectedSchedule);
                if (success)
                {
                    await LoadAsync();
                    SelectedSchedule = new Schedule();
                    Message = "Запись расписания добавлена.";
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
            return SelectedSchedule != null && SelectedSchedule.ScheduleId > 0; // Пример: PK - число
        }

        private async Task UpdateAsync()
        {
            if (SelectedSchedule == null) return;

            try
            {
                var success = await _scheduleService.UpdateAsync(SelectedSchedule);
                if (success)
                {
                    await LoadAsync();
                    Message = "Запись расписания обновлена.";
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
            return SelectedSchedule != null && SelectedSchedule.ScheduleId > 0; // Пример: PK - число
        }

        private async Task DeleteAsync()
        {
            if (SelectedSchedule == null) return;

            try
            {
                var success = await _scheduleService.DeleteAsync(SelectedSchedule.ScheduleId); // Используем числовой PK
                if (success)
                {
                    await LoadAsync();
                    SelectedSchedule = new Schedule();
                    Message = "Запись расписания удалена.";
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