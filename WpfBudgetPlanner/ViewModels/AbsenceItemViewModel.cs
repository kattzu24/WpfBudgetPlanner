using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.ViewModels
{
    public class AbsenceItemViewModel : BaseViewModel
    {
        public Absence Model { get; private set; }

        public AbsenceItemViewModel(Absence model)
        {
            Model = model;
        }

        public int Id
        {
            get => Model.AbsenceId;
            set { Model.AbsenceId = value; OnPropertyChanged(); }
        }

        public DateOnly DayOfAbsence
        {
            get => Model.DayOfAbsence;
            set
            {
                Model.DayOfAbsence = value;
                OnPropertyChanged();
            }
        }

        public decimal CalculatedDeduction
        {
            get => Model.CalculatedDeduction;
            set { Model.CalculatedDeduction = value; OnPropertyChanged(); }
        }

        public decimal CalculatedBenefit
        {
            get => Model.CalculatedBenefit;
            set { Model.CalculatedBenefit = value; OnPropertyChanged(); }
        }
    }
}
