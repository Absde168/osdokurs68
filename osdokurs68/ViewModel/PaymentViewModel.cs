using osdokurs68.Model;
using osdokurs68.Services;
using osdokurs68.Utills;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class PaymentViewModel : ViewModelBase
    {
        private readonly PaymentService _paymentService;

        public PaymentViewModel(PaymentService paymentService)
        {
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));

            Payments = new ObservableCollection<Payment>();
            LoadCommand = new RelayCommand(async (o) => await LoadAsync());
            SaveCommand = new RelayCommand(async (o) => await SaveAsync(), CanSave);
            UpdateCommand = new RelayCommand(async (o) => await UpdateAsync(), CanUpdate);
            DeleteCommand = new RelayCommand(async (o) => await DeleteAsync(), CanDelete);

            LoadCommand.Execute(null);
        }

        private ObservableCollection<Payment> _payments;
        public ObservableCollection<Payment> Payments
        {
            get => _payments;
            set
            {
                _payments = value;
                OnPropertyChanged();
            }
        }

        private Payment _selectedPayment = new Payment();
        public Payment SelectedPayment
        {
            get => _selectedPayment;
            set
            {
                _selectedPayment = value;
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
                var data = await _paymentService.GetAllAsync();
                Payments.Clear();
                foreach (var item in data)
                {
                    Payments.Add(item);
                }
                Message = $"Загружено {Payments.Count} платежей.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool CanSave(object obj)
        {
            return SelectedPayment != null && SelectedPayment.SubscriptionId > 0;
        }

        private async Task SaveAsync()
        {
            if (SelectedPayment == null) return;

            try
            {
                var success = await _paymentService.AddAsync(SelectedPayment);
                if (success)
                {
                    await LoadAsync();
                    SelectedPayment = new Payment();
                    Message = "Платеж добавлен.";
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
            return SelectedPayment != null && SelectedPayment.PaymentId > 0; // PK
        }

        private async Task UpdateAsync()
        {
            if (SelectedPayment == null) return;

            try
            {
                var success = await _paymentService.UpdateAsync(SelectedPayment);
                if (success)
                {
                    await LoadAsync();
                    Message = "Платеж обновлен.";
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
            return SelectedPayment != null && SelectedPayment.PaymentId > 0; // PK
        }

        private async Task DeleteAsync()
        {
            if (SelectedPayment == null) return;

            try
            {
                var success = await _paymentService.DeleteAsync(SelectedPayment.PaymentId);
                if (success)
                {
                    await LoadAsync();
                    SelectedPayment = new Payment();
                    Message = "Платеж удален.";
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