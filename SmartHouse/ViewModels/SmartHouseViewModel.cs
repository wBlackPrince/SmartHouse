using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Media;
using ReactiveUI;

namespace SmartHouse.ViewModels;

public class SmartHouseViewModel: ReactiveObject
{
    public SmartHouseViewModel()
    {
        SwitchLightCommand = ReactiveCommand.Create(SwitchLivingRoomLight);

        Light = new SolidColorBrush(Colors.Beige);
        DarkLight = new SolidColorBrush(Colors.Black);

        LivingRoomLight = DarkLight;
        KitchenLight = DarkLight;
        BalconyLight = DarkLight;
        BedroomLight = DarkLight;
    }
    
    public ObservableCollection<string> Logs { get; } = new ObservableCollection<string>();

    private void AddLog(string log)
    {
        Logs.Add(log);
    }


    private IBrush Light;
    private IBrush DarkLight;
    public IBrush? LivingRoomLight { get; private set; }
    public IBrush? BedroomLight { get; private set; }
    public IBrush? KitchenLight { get; private set; }
    public IBrush? BalconyLight { get; private set; }
    
    
    public ICommand SwitchLightCommand { get; }
    
    public ICommand WashDishesCommand { get; }
    
    public ICommand ControlFridgeCommand { get; }
    
    public ICommand ControlWindowsCommand { get; }
    
    public ICommand ControlHeatingCommand { get; }
    
    public ICommand ProtectHomeCommand { get; }

    public void EnableLight()
    {
        Logs.Clear();
        
        AddLog("Enabling light in kitchen...");
        KitchenLight = Light;
        this.RaisePropertyChanged(nameof(KitchenLight));
        
        AddLog("Enabling light in holl...");
        BedroomLight = Light;
        this.RaisePropertyChanged(nameof(BedroomLight));
        
        AddLog("Enabling light in living room...");
        LivingRoomLight = Light;
        this.RaisePropertyChanged(nameof(LivingRoomLight));
        
        AddLog("Enabling light in balcony...");
        BalconyLight = Light;
        this.RaisePropertyChanged(nameof(BalconyLight));
    }
    
    public void DisableLight()
    {
        Logs.Clear();
        
        AddLog("Disabling light in kitchen...");
        KitchenLight = DarkLight;
        this.RaisePropertyChanged(nameof(KitchenLight));
        
        AddLog("Disabling light in holl...");
        BedroomLight = DarkLight;
        this.RaisePropertyChanged(nameof(BedroomLight));
        
        AddLog("Disabling light in living room...");
        LivingRoomLight = DarkLight;
        this.RaisePropertyChanged(nameof(LivingRoomLight));
        
        AddLog("Disabling light in balcony...");
        BalconyLight = DarkLight;
        this.RaisePropertyChanged(nameof(BalconyLight));
    }

    public void SwitchLivingRoomLight()
    {
        Logs.Clear();
        if (LivingRoomLight == DarkLight)
        {
            AddLog("Enabling light...");
            LivingRoomLight = Light;
            this.RaisePropertyChanged(nameof(LivingRoomLight));
        }
        else
        {
            AddLog("Disabling light...");
            LivingRoomLight = DarkLight;
            this.RaisePropertyChanged(nameof(LivingRoomLight));
        }
    }
    
    public void WashDishes()
    {
        Logs.Clear();
        AddLog("Washing dishes...");
    }
}