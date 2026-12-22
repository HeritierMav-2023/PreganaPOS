using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PreganaPOS.Desktop.Commands;

namespace PreganaPOS.Desktop.ViewModels;

public sealed class UCMainViewModel : INotifyPropertyChanged
{
    private object _currentViewModel;

    public UCMainViewModel()
    {
        Dashboard = new DashboardViewModel(
        [
            new DashboardModuleViewModel("Point de vente", "Enregistrer les ventes et encaisser les clients.", true),
            new DashboardModuleViewModel("Gestion des ventes", "Consulter les ventes et suivre leur traitement."),
            new DashboardModuleViewModel("Direction des ventes", "Suivre les performances et les indicateurs."),
            new DashboardModuleViewModel("Gestion des stocks", "Consulter et organiser les stocks."),
            new DashboardModuleViewModel("Produits endommagés", "Suivre les articles endommagés."),
            new DashboardModuleViewModel("Gestion des dépenses", "Consulter et suivre les dépenses."),
            new DashboardModuleViewModel("Gestion des achats", "Suivre les commandes et les achats."),
            new DashboardModuleViewModel("Retours", "Consulter les retours de marchandises."),
            new DashboardModuleViewModel("Clients et échéances", "Retrouver les clients et leurs échéances.")
        ]);

        NavigateCommand = new RelayCommand(
            NavigateToModule,
            parameter => parameter is DashboardModuleViewModel { IsAvailable: true });
        NavigateBackCommand = new RelayCommand(_ => CurrentViewModel = Dashboard);
        _currentViewModel = Dashboard;
    }

    public DashboardViewModel Dashboard { get; }

    public ICommand NavigateCommand { get; }

    public ICommand NavigateBackCommand { get; }

    public object CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            if (ReferenceEquals(_currentViewModel, value))
            {
                return;
            }

            _currentViewModel = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void NavigateToModule(object? parameter)
    {
        if (parameter is DashboardModuleViewModel { IsAvailable: true } module)
        {
            CurrentViewModel = new PointOfSaleViewModel(NavigateBackCommand, module.Title);
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public sealed class DashboardViewModel(IReadOnlyList<DashboardModuleViewModel> modules)
{
    public IReadOnlyList<DashboardModuleViewModel> Modules { get; } = modules;
}

public sealed class DashboardModuleViewModel(string title, string description, bool isAvailable = false)
{
    public string Title { get; } = title;

    public string Description { get; } = description;

    public bool IsAvailable { get; } = isAvailable;

    public string StatusText => IsAvailable ? "Disponible" : "Bientôt disponible";
}

public sealed class PointOfSaleViewModel(ICommand navigateBackCommand, string title)
{
    public ICommand NavigateBackCommand { get; } = navigateBackCommand;

    public string Title { get; } = title;
}
