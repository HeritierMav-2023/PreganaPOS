using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PreganaPOS.Application.Features.Goods.Dtos;
using PreganaPOS.Desktop.Commands;
using PreganaPOS.Desktop.Services;

namespace PreganaPOS.Desktop.ViewModels;

public sealed class POSViewModel : INotifyPropertyChanged
{
    private readonly IApplicationService _goodsService;
    private GoodsDto? _goodsDraft;

    public POSViewModel(IApplicationService goodsService)
    {
        _goodsService = goodsService ?? throw new ArgumentNullException(nameof(goodsService));
        CreateGoodsCommand = new AsyncRelayCommand(
            CreateGoodsAsync,
            () => GoodsDraft is not null);
    }

    public ObservableCollection<GoodsDto> Goods { get; } = new();

    public AsyncRelayCommand CreateGoodsCommand { get; }

    public GoodsDto? GoodsDraft
    {
        get => _goodsDraft;
        set
        {
            if (Equals(_goodsDraft, value))
            {
                return;
            }

            _goodsDraft = value;
            OnPropertyChanged();
            CreateGoodsCommand.NotifyCanExecuteChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private async Task CreateGoodsAsync()
    {
        var goods = GoodsDraft
            ?? throw new InvalidOperationException("A goods draft is required.");

        await _goodsService.CreateGoodsAsync(goods);
        Goods.Add(goods);
        GoodsDraft = null;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
