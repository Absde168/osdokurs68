using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class TrainerViewModel : ViewModelBase
    {
        private readonly TrainerService _trainerService;

        public TrainerViewModel(TrainerService trainerService)
        {
            _trainerService = trainerService ?? throw new ArgumentNullException(nameof(trainerService));

            Trainers = new ObservableCollection<Trainer>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Trainer> _trainers;
        public ObservableCollection<Trainer> Trainers
        {
            get => _trainers;
            set
            {
                _trainers = value;
                OnPropertyChanged();
            }
        }

        private Trainer _selectedTrainer = new Trainer();
        public Trainer SelectedTrainer
        {
            get => _selectedTrainer;
            set
            {
                _selectedTrainer = value;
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
                var data = await _trainerService.GetAllAsync();
                Trainers.Clear();
                foreach (var item in data)
                {
                    Trainers.Add(item);
                }
                Message = $"Загружено {Trainers.Count} тренеров.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedTrainer != null && !string.IsNullOrWhiteSpace(SelectedTrainer.FullName);
        }

        private async Task SaveAsync()
        {
            if (SelectedTrainer == null) return;

            try
            {
                var success = await _trainerService.AddAsync(SelectedTrainer);
                if (success)
                {
                    await LoadAsync();
                    SelectedTrainer = new Trainer();
                    Message = "Тренер добавлен.";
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
            return SelectedTrainer != null && SelectedTrainer.TrainerId > 0; // Пример: PK - число
        }

        private async Task UpdateAsync()
        {
            if (SelectedTrainer == null) return;

            try
            {
                var success = await _trainerService.UpdateAsync(SelectedTrainer);
                if (success)
                {
                    await LoadAsync();
                    Message = "Тренер обновлен.";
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
            return SelectedTrainer != null && SelectedTrainer.TrainerId > 0; // Пример: PK - число
        }

        private async Task DeleteAsync()
        {
            if (SelectedTrainer == null) return;

            try
            {
                var success = await _trainerService.DeleteAsync(SelectedTrainer.TrainerId); // Используем числовой PK
                if (success)
                {
                    await LoadAsync();
                    SelectedTrainer = new Trainer();
                    Message = "Тренер удален.";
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