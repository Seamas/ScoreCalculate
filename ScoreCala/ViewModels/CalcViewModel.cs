using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ScoreCala.ViewModels;


/// <summary>
/// 使用MVVM Toolkit
/// 1 使用 [ObservableProperty], 只能作用于字段，不能使用于属性
/// 2 使用 [RelayCommand]，只能作用于方法，不能使用于属性，生成的命令名称为 方法名 + Command
/// </summary>
public partial class CalcViewModel : ViewModelBase
{
    /// <summary>
    /// 全歼敌人
    /// </summary>
    [ObservableProperty]
    private bool _enemy = false;
    
    /// <summary>
    /// 神器
    /// </summary>
    [ObservableProperty]
    private bool _artifact = false;
    
    /// <summary>
    /// 通关天数
    /// </summary>
    [ObservableProperty]
    private int _days = 0;

    /// <summary>
    /// 城镇数
    /// </summary>
    [ObservableProperty]
    private int _towns = 0;
    
    /// <summary>
    /// 难度系数
    /// </summary>
    [ObservableProperty]
    private double _difficulty = 1.0;


    [ObservableProperty]
    private string _score = string.Empty;
    
    
    public List<DifficultyOption> DifficultyOptions { get; } =
    [
        new DifficultyOption { DisplayName = "容易", Value = 0.8 },
        new DifficultyOption { DisplayName = "一般", Value = 1.0 },
        new DifficultyOption { DisplayName = "较难", Value = 1.3 },
        new DifficultyOption { DisplayName = "专家级", Value = 1.6 },
        new DifficultyOption { DisplayName = "极难", Value = 2.0 }
    ];


    #region 命令绑定

    [RelayCommand(CanExecute = nameof(CanCalculate))]
    private void Calculate()
    {
        double result = 200 + (Enemy ? 25 : 0) + (Artifact ? 25 : 0);
        result -= Math.Floor((Days + 10) * 1.0 / (Towns + 5));
        result *= Difficulty;
        
        Score = Math.Floor(result).ToString("F0");
    }
    
    private bool CanCalculate()
    {
        return Days > 0 && Towns > 0;
    }
    
    /// <summary>
    /// 由于 Days 和 Towns 变化会影响命令的可执行状态，所以需要在它们变化时通知命令状态变化
    /// 缺少这2个方法的话，命令的 CanExecute 不会自动更新
    /// </summary>
    /// <param name="value"></param>
    partial void OnDaysChanged(int value)
    {
        CalculateCommand.NotifyCanExecuteChanged();
    }
    
    /// <summary>
    /// 由于 Days 和 Towns 变化会影响命令的可执行状态，所以需要在它们变化时通知命令状态变化
    /// 缺少这2个方法的话，命令的 CanExecute 不会自动更新
    /// </summary>
    /// <param name="value"></param>
    partial void OnTownsChanged(int value)
    {
        CalculateCommand.NotifyCanExecuteChanged();
    }
    
    #endregion

    
    
}


public class DifficultyOption
{
    public string DisplayName { get; set; } = string.Empty;
    public double Value { get; set; }
}