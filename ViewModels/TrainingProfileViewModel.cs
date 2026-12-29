using FitAgent.Models;
using FitAgent.Views;
using System.Globalization;
using System.Text.RegularExpressions;

namespace FitAgent.ViewModels;

public class TrainingProfileViewModel : ViewModelBase
{
    public string[] Experiences { get; } = ["Beginner", "Intermediate", "Advanced"];
    public string[] Goals { get; } =
    [
        "Build Muscle", "Build Strength", "Improve Endurance",
        "Improve Flexibility", "Improve General Fitness", "Improve Balance"
    ];

    public LimitationOption[] Options { get; } =
    [
        new("None"), new("Knee Problems"), new("Back Problems"),
        new("Shoulder Problems"), new("Wrist Problems"), new("Ankle Problems"),
        new("Hip Problems"), new("Other")
    ];

    private string _age = "";
    private string _weight = "";
    private string _details = "";
    private string? _experience;
    private string? _mainGoal;
    private bool _finished;
    private readonly Action<TrainingProfile> _complete;

    private readonly INavigation _navigation;
    public bool IsRegistration { get; } = true;
    public bool IsEditing => !IsRegistration;
    public string SaveText => IsRegistration ? "Save & Continue" : "Save";
    public string BackText => IsRegistration ? "Back" : "Cancel";

    // Edit a separate draft so cancelling never changes the saved profile.
    public TrainingProfileViewModel(INavigation navigation, User user)
        : this(navigation, profile => user.TrainingProfile = profile)
    {
        IsRegistration = false;
        var saved = user.TrainingProfile;
        if (saved == null) return;

        Age = saved.Age.ToString(CultureInfo.InvariantCulture);
        Experience = saved.Experience;
        MainGoal = saved.MainGoal;
        Weight = saved.WeightKg?.ToString(CultureInfo.InvariantCulture) ?? "";
        Details = saved.OtherDetails ?? "";
        foreach (var option in Options)
            option.IsChecked = option.Name == "None"
                ? saved.Limitations.Length == 0
                : saved.Limitations.Contains(option.Name);
    }

    public Command SaveCommand { get; }
    public Command BackCommand { get; }

    public TrainingProfileViewModel(INavigation navigation, Action<TrainingProfile> complete)
    {
        _navigation = navigation;
        _complete = complete;
        SaveCommand = new Command(Save, CanSave);
        BackCommand = new Command(async () =>
        {
            if (_finished) return;
            if (IsRegistration)
            {
                if (navigation.NavigationStack.LastOrDefault() is TrainingProfilePage)
                    await navigation.PopAsync();
                return;
            }

            _finished = true;
            SaveCommand.ChangeCanExecute();
            await navigation.PopModalAsync();
        });

        foreach (var option in Options)
            option.PropertyChanged += (_, _) => UpdateLimitations(option);
    }

    public string Age
    {
        get => _age;
        set { _age = value ?? ""; OnPropertyChanged(); RefreshValidation(); }
    }

    public string Weight
    {
        get => _weight;
        set { _weight = value ?? ""; OnPropertyChanged(); RefreshValidation(); }
    }

    public string? Experience
    {
        get => _experience;
        set { _experience = value; OnPropertyChanged(); RefreshValidation(); }
    }

    public string? MainGoal
    {
        get => _mainGoal;
        set { _mainGoal = value; OnPropertyChanged(); RefreshValidation(); }
    }

    public string Details
    {
        get => _details;
        set { _details = value ?? ""; OnPropertyChanged(); RefreshValidation(); }
    }

    public bool HasOther => Options.Any(o => o.Name == "Other" && o.IsChecked);
    public bool ShowDetailsError => HasOther && Details.Trim().Length is < 3 or > 200;
    public bool ShowAgeError => Age.Length > 0 && !ValidAge;
    public bool ShowWeightError => Weight.Length > 0 && !ValidWeight;

    private bool ValidAge => int.TryParse(Age, NumberStyles.None, CultureInfo.InvariantCulture,
        out int age) && age is >= 14 and <= 100;

    // Accept either decimal separator, without interpreting commas as thousands.
    private string NormalizedWeight => Weight.Replace(',', '.');
    private bool ValidWeight => Regex.IsMatch(NormalizedWeight, @"\A[0-9]+(\.[0-9])?\z")
        && decimal.TryParse(NormalizedWeight, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal kg) && kg > 0;

    private void UpdateLimitations(LimitationOption changed)
    {
        if (changed.IsChecked)
        {
            foreach (var option in Options)
            {
                if (option != changed && (changed.Name == "None" || option.Name == "None"))
                    option.IsChecked = false;
            }
        }
        OnPropertyChanged(nameof(HasOther));
        RefreshValidation();
    }

    private void RefreshValidation()
    {
        OnPropertyChanged(nameof(ShowAgeError));
        OnPropertyChanged(nameof(ShowWeightError));
        OnPropertyChanged(nameof(ShowDetailsError));
        SaveCommand.ChangeCanExecute();
    }

    private bool CanSave() => !_finished && ValidAge && !ShowWeightError
        && Experience != null && Experiences.Contains(Experience)
        && MainGoal != null && Goals.Contains(MainGoal)
        && Options.Any(o => o.IsChecked) && !ShowDetailsError;

    private async void Save()
    {
        if (!CanSave()) return;
        _finished = true;
        SaveCommand.ChangeCanExecute();
        _complete(new TrainingProfile
        {
            Age = int.Parse(Age, CultureInfo.InvariantCulture),
            Experience = Experience!,
            MainGoal = MainGoal!,
            Limitations = Options.Where(o => o.IsChecked && o.Name != "None")
                                 .Select(o => o.Name).ToArray(),
            OtherDetails = HasOther ? Details.Trim() : null,
            WeightKg = Weight.Length == 0 ? null : decimal.Parse(NormalizedWeight, CultureInfo.InvariantCulture)
        });
        if (!IsRegistration)
            await _navigation.PopModalAsync();
    }
}

public class LimitationOption(string name) : ViewModelBase
{
    public string Name { get; } = name;
    private bool _isChecked;
    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (_isChecked == value) return;
            _isChecked = value;
            OnPropertyChanged();
        }
    }
}
