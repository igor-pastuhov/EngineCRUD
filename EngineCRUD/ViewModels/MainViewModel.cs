using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EngineCRUD.Models;
using EngineCRUD.Services;
using System.Collections.ObjectModel;

namespace EngineCRUD.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly EngineService _engineService;

    public MainViewModel()
    {
        _engineService = new EngineService();
        LoadEnginesCommand = new AsyncRelayCommand(LoadEnginesAsync);
        SaveEngineCommand = new AsyncRelayCommand(SaveEngineAsync);
        DeleteEngineCommand = new AsyncRelayCommand<Engine>(DeleteEngineAsync);
        LoadEnginesAsync();
    }

    [ObservableProperty]
    private ObservableCollection<Engine> engines = new();

    [ObservableProperty]
    private Engine currentEngine = new();

    [ObservableProperty]
    private bool isEditing; // флаг для переключения "Добавить/Обновить"

    public IAsyncRelayCommand LoadEnginesCommand { get; }
    public IAsyncRelayCommand SaveEngineCommand { get; }
    public IAsyncRelayCommand<Engine> DeleteEngineCommand { get; }

    private async Task LoadEnginesAsync()
    {
        var list = await _engineService.GetEnginesAsync();
        Engines.Clear();
        foreach (var e in list)
            Engines.Add(e);
    }

    private async Task SaveEngineAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentEngine.Name))
            return;

        if (IsEditing)
            await _engineService.UpdateEngineAsync(CurrentEngine);
        else
            await _engineService.AddEngineAsync(CurrentEngine);

        await LoadEnginesAsync();
        ClearForm();
    }

    private async Task DeleteEngineAsync(Engine engine)
    {
        if (engine == null) return;
        bool confirm = await Application.Current.MainPage.DisplayAlert("Удаление",
            $"Удалить двигатель {engine.Name}?", "Да", "Нет");
        if (!confirm) return;

        await _engineService.DeleteEngineAsync(engine);
        await LoadEnginesAsync();
    }

    private void ClearForm()
    {
        CurrentEngine = new Engine();
        IsEditing = false;
    }

    // Вызывается при выборе элемента для редактирования
    [RelayCommand]
    private void EditEngine(Engine engine)
    {
        CurrentEngine = new Engine
        {
            Id = engine.Id,
            Name = engine.Name,
            Power = engine.Power,
            Cost = engine.Cost
        };
        IsEditing = true;
    }
}