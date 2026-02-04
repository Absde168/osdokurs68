using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class SubscriptionViewModel : ViewModelBase
    {
        private readonly SubscriptionService _subscriptionService;

        public SubscriptionViewModel(SubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));

            Subscriptions = new ObservableCollection<Subscription>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Subscription> _subscriptions;
        public ObservableCollection<Subscription> Subscriptions
        {
            get => _subscriptions;
            set
            {
                _subscriptions = value;
                OnPropertyChanged();
            }
        }

        private Subscription _selectedSubscription = new Subscription();
        public Subscription SelectedSubscription
        {
            get => _selectedSubscription;
            set
            {
                _selectedSubscription = value;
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
                var data = await _subscriptionService.GetAllAsync();
                Subscriptions.Clear();
                foreach (var item in data)
                {
                    Subscriptions.Add(item);
                }
                Message = $"Загружено {Subscriptions.Count} абонементов.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedSubscription != null && !string.IsNullOrWhiteSpace(SelectedSubscription.Name);
        }

        private async Task SaveAsync()
        {
            if (SelectedSubscription == null) return;

            try
            {
                var success = await _subscriptionService.AddAsync(SelectedSubscription);
                if (success)
                {
                    await LoadAsync();
                    SelectedSubscription = new Subscription();
                    Message = "Абонемент добавлен.";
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
            return SelectedSubscription != null && SelectedSubscription.SubscriptionId > 0;
        }

        private async Task UpdateAsync()
        {
            if (SelectedSubscription == null) return;

            try
            {
                var success = await _subscriptionService.UpdateAsync(SelectedSubscription);
                if (success)
                {
                    await LoadAsync();
                    Message = "Абонемент обновлен.";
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
            return SelectedSubscription != null && SelectedSubscription.SubscriptionId > 0;
        }

        private async Task DeleteAsync()
        {
            if (SelectedSubscription == null) return;

            try
            {
                var success = await _subscriptionService.DeleteAsync(SelectedSubscription.SubscriptionId);
                if (success)
                {
                    await LoadAsync();
                    SelectedSubscription = new Subscription();
                    Message = "Абонемент удален.";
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