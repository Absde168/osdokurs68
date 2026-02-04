using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class ClientViewModel : ViewModelBase
    {
        private readonly ClientService _clientService;

        public ClientViewModel(ClientService clientService)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));

            Clients = new ObservableCollection<Client>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Client> _clients;
        public ObservableCollection<Client> Clients
        {
            get => _clients;
            set
            {
                _clients = value;
                OnPropertyChanged();
            }
        }

        private Client _selectedClient = new Client();
        public Client SelectedClient
        {
            get => _selectedClient;
            set
            {
                _selectedClient = value;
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
                var data = await _clientService.GetAllAsync();
                Clients.Clear();
                foreach (var item in data)
                {
                    Clients.Add(item);
                }
                Message = $"Загружено {Clients.Count} клиентов.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedClient != null && !string.IsNullOrWhiteSpace(SelectedClient.FullName);
        }

        private async Task SaveAsync()
        {
            if (SelectedClient == null) return;

            try
            {
                var success = await _clientService.AddAsync(SelectedClient);
                if (success)
                {
                    await LoadAsync();
                    SelectedClient = new Client();
                    Message = "Клиент добавлен.";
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
            return SelectedClient != null && SelectedClient.SubscriptionId > 0;
        }

        private async Task UpdateAsync()
        {
            if (SelectedClient == null) return;

            try
            {
                var success = await _clientService.UpdateAsync(SelectedClient);
                if (success)
                {
                    await LoadAsync();
                    Message = "Клиент обновлен.";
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
            return SelectedClient != null && SelectedClient.SubscriptionId > 0;
        }

        private async Task DeleteAsync()
        {
            if (SelectedClient == null) return;

            try
            {
                var success = await _clientService.DeleteAsync(SelectedClient.SubscriptionId);
                if (success)
                {
                    await LoadAsync();
                    SelectedClient = new Client();
                    Message = "Клиент удален.";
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