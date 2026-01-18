using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfBudgetPlanner.Command;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Services;

namespace WpfBudgetPlanner.ViewModels
{
    public class AbsenceViewModel : BaseViewModel
    {
        private readonly IAbsenceService _absenceService;

        public ObservableCollection<Absence> Absences { get; set; } = [];

        private Absence? _selectedAbsence;
        public Absence? SelectedAbsence
        {
            get => _selectedAbsence;
            set
            {
                _selectedAbsence = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadAbsencesCommand { get; }
        public ICommand AddAbsenceCommand { get; }
        public ICommand DeleteAbsenceCommand { get; }

        public AbsenceViewModel(IAbsenceService absenceService)
        {
            _absenceService = absenceService;


            LoadAbsencesCommand = new RelayCommand(async param => await LoadAbsencesAsync());
            AddAbsenceCommand = new RelayCommand(async _ => await AddAbsenceAsync());
            DeleteAbsenceCommand = new RelayCommand(async param => await DeleteAbsenceAsync());


            _ = LoadAbsencesAsync();
        }

        public async Task LoadAbsencesAsync()
        {
            var list = await _absenceService.GetAllAbsencesAsync();
            Absences.Clear();
            foreach (var a in list)
                Absences.Add(a);
        }

        public async Task AddAbsenceAsync()
        {
            var newAbsence = new Absence
            {
                Type = AbsenceType.Sick,
                DayOfAbsence = DateOnly.FromDateTime(DateTime.Today),
                CalculatedDeduction = 0,
                CalculatedBenefit = 0,
                AbsentPerson = "Okänd"
            };

            await _absenceService.AddAbsenceAsync(newAbsence);
            Absences.Add(newAbsence);
        }

        public async Task DeleteAbsenceAsync()
        {
            if (SelectedAbsence == null) return;

            await _absenceService.DeleteAbsenceAsync(SelectedAbsence.AbsenceId);
            Absences.Remove(SelectedAbsence);
        }
        public async Task LoadAsync()
        {
            var list = await _absenceService.GetAllAbsencesAsync();
            Absences.Clear();
            foreach (var a in list)
                Absences.Add(a);
        }
    }
}
