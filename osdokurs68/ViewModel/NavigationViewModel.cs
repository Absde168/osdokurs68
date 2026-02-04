using osdokurs68.Services;
using osdokurs68.Utills;
using System.Windows.Input;

namespace osdokurs68.ViewModel
{
    public class NavigationViewModel : ViewModelBase
    {
        private readonly HomeViewModel _homeViewModel;
        private readonly ClientService _clientService;
        private readonly SubscriptionService _subscriptionService;
        private readonly TrainerService _trainerService;
        private readonly ExerciseService _exerciseService;
        private readonly ScheduleService _scheduleService;
        private readonly GroupService _groupService;
        private readonly FacilityService _facilityService;
        private readonly EquipmentService _equipmentService;
        private readonly PaymentService _paymentService; // Добавлено

        public NavigationViewModel(
            HomeViewModel homeViewModel,
            ClientService clientService,
            SubscriptionService subscriptionService,
            TrainerService trainerService,
            ExerciseService exerciseService,
            ScheduleService scheduleService,
            GroupService groupService,
            FacilityService facilityService,
            EquipmentService equipmentService,
            PaymentService paymentService) // Добавлено
        {
            _homeViewModel = homeViewModel;
            _clientService = clientService;
            _subscriptionService = subscriptionService;
            _trainerService = trainerService;
            _exerciseService = exerciseService;
            _scheduleService = scheduleService;
            _groupService = groupService;
            _facilityService = facilityService;
            _equipmentService = equipmentService;
            _paymentService = paymentService; // Добавлено

            NavigateToHomeCommand = new RelayCommand(NavigateToHome);
            NavigateToClientsCommand = new RelayCommand(NavigateToClients);
            NavigateToSubscriptionsCommand = new RelayCommand(NavigateToSubscriptions);
            NavigateToTrainersCommand = new RelayCommand(NavigateToTrainers);
            NavigateToExercisesCommand = new RelayCommand(NavigateToExercises);
            NavigateToSchedulesCommand = new RelayCommand(NavigateToSchedules);
            NavigateToGroupsCommand = new RelayCommand(NavigateToGroups);
            NavigateToFacilitiesCommand = new RelayCommand(NavigateToFacilities);
            NavigateToEquipmentCommand = new RelayCommand(NavigateToEquipment);
            NavigateToPaymentsCommand = new RelayCommand(NavigateToPayments); // Добавлено

            NavigateToHome(null);
        }

        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public ICommand NavigateToHomeCommand { get; }
        public ICommand NavigateToClientsCommand { get; }
        public ICommand NavigateToSubscriptionsCommand { get; }
        public ICommand NavigateToTrainersCommand { get; }
        public ICommand NavigateToExercisesCommand { get; }
        public ICommand NavigateToSchedulesCommand { get; }
        public ICommand NavigateToGroupsCommand { get; }
        public ICommand NavigateToFacilitiesCommand { get; }
        public ICommand NavigateToEquipmentCommand { get; }
        public ICommand NavigateToPaymentsCommand { get; } // Добавлено

        private void NavigateToHome(object parameter)
        {
            CurrentViewModel = _homeViewModel;
        }

        private void NavigateToClients(object parameter)
        {
            CurrentViewModel = new ClientViewModel(_clientService);
        }

        private void NavigateToSubscriptions(object parameter)
        {
            CurrentViewModel = new SubscriptionViewModel(_subscriptionService);
        }

        private void NavigateToTrainers(object parameter)
        {
            CurrentViewModel = new TrainerViewModel(_trainerService);
        }

        private void NavigateToExercises(object parameter)
        {
            CurrentViewModel = new ExerciseViewModel(_exerciseService);
        }

        private void NavigateToSchedules(object parameter)
        {
            CurrentViewModel = new ScheduleViewModel(_scheduleService);
        }

        private void NavigateToGroups(object parameter)
        {
            CurrentViewModel = new GroupViewModel(_groupService);
        }

        private void NavigateToFacilities(object parameter)
        {
            CurrentViewModel = new FacilityViewModel(_facilityService);
        }

        private void NavigateToEquipment(object parameter)
        {
            CurrentViewModel = new EquipmentViewModel(_equipmentService);
        }

        private void NavigateToPayments(object parameter) // Добавлено
        {
            CurrentViewModel = new PaymentViewModel(_paymentService);
        }
    }
}