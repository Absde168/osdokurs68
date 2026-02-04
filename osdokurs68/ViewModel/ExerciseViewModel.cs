using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class ExerciseViewModel : ViewModelBase
    {
        private readonly ExerciseService _exerciseService;

        public ExerciseViewModel(ExerciseService exerciseService)
        {
            _exerciseService = exerciseService ?? throw new ArgumentNullException(nameof(exerciseService));

            Exercises = new ObservableCollection<Exercise>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Exercise> _exercises;
        public ObservableCollection<Exercise> Exercises
        {
            get => _exercises;
            set
            {
                _exercises = value;
                OnPropertyChanged();
            }
        }

        private Exercise _selectedExercise = new Exercise();
        public Exercise SelectedExercise
        {
            get => _selectedExercise;
            set
            {
                _selectedExercise = value;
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
                var data = await _exerciseService.GetAllAsync();
                Exercises.Clear();
                foreach (var item in data)
                {
                    Exercises.Add(item);
                }
                Message = $"Загружено {Exercises.Count} занятий.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedExercise != null && !string.IsNullOrWhiteSpace(SelectedExercise.ExerciseName);
        }

        private async Task SaveAsync()
        {
            if (SelectedExercise == null) return;

            try
            {
                var success = await _exerciseService.AddAsync(SelectedExercise);
                if (success)
                {
                    await LoadAsync();
                    SelectedExercise = new Exercise();
                    Message = "Занятие добавлено.";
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
            return SelectedExercise != null && !string.IsNullOrWhiteSpace(SelectedExercise.ExerciseName); // Пример: PK - строка
        }

        private async Task UpdateAsync()
        {
            if (SelectedExercise == null) return;

            try
            {
                var success = await _exerciseService.UpdateAsync(SelectedExercise);
                if (success)
                {
                    await LoadAsync();
                    Message = "Занятие обновлено.";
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
            return SelectedExercise != null && !string.IsNullOrWhiteSpace(SelectedExercise.ExerciseName); // Пример: PK - строка
        }

        private async Task DeleteAsync()
        {
            if (SelectedExercise == null) return;

            try
            {
                var success = await _exerciseService.DeleteAsync(SelectedExercise.ExerciseName); // Используем строковый PK
                if (success)
                {
                    await LoadAsync();
                    SelectedExercise = new Exercise();
                    Message = "Занятие удалено.";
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