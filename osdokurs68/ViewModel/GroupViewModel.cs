using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using osdokurs68.Model;

namespace osdokurs68.ViewModel
{
    public class GroupViewModel : ViewModelBase
    {
        private readonly GroupService _groupService;

        public GroupViewModel(GroupService groupService)
        {
            _groupService = groupService ?? throw new ArgumentNullException(nameof(groupService));

            Groups = new ObservableCollection<Group>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Group> _groups;
        public ObservableCollection<Group> Groups
        {
            get => _groups;
            set
            {
                _groups = value;
                OnPropertyChanged();
            }
        }

        private Group _selectedGroup = new Group();
        public Group SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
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
                var data = await _groupService.GetAllAsync();
                Groups.Clear();
                foreach (var item in data)
                {
                    Groups.Add(item);
                }
                Message = $"Загружено {Groups.Count} групп.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedGroup != null && SelectedGroup.GroupNumber > 0; // Пример: PK - число
        }

        private async Task SaveAsync()
        {
            if (SelectedGroup == null) return;

            try
            {
                var success = await _groupService.AddAsync(SelectedGroup);
                if (success)
                {
                    await LoadAsync();
                    SelectedGroup = new Group();
                    Message = "Группа добавлена.";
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
            return SelectedGroup != null && SelectedGroup.GroupNumber > 0; // Пример: PK - число
        }

        private async Task UpdateAsync()
        {
            if (SelectedGroup == null) return;

            try
            {
                var success = await _groupService.UpdateAsync(SelectedGroup);
                if (success)
                {
                    await LoadAsync();
                    Message = "Группа обновлена.";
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
            return SelectedGroup != null && SelectedGroup.GroupNumber > 0; // Пример: PK - число
        }

        private async Task DeleteAsync()
        {
            if (SelectedGroup == null) return;

            try
            {
                var success = await _groupService.DeleteAsync(SelectedGroup.GroupNumber); // Используем числовой PK
                if (success)
                {
                    await LoadAsync();
                    SelectedGroup = new Group();
                    Message = "Группа удалена.";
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