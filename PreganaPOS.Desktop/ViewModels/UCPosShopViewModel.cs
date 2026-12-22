using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PreganaPOS.Application.Features.Goods.Dtos;
using PreganaPOS.Desktop.Services;


namespace PreganaPOS.Desktop.ViewModels
{
    public sealed class UCPosShopViewModel : INotifyPropertyChanged
    {
        private readonly IApplicationService _applicationService;
        private bool _isLoading;
        private string? _errorMessage;

        public UCPosShopViewModel()
            : this(new GoodsServiceMock())
        {
        }

        public UCPosShopViewModel(IApplicationService applicationService)
        {
            _applicationService = applicationService
                ?? throw new ArgumentNullException(nameof(applicationService));
        }

        public ObservableCollection<GoodsDto> View { get; } = new();

        public bool IsLoading
        {
            get => _isLoading;
            private set
            {
                if (_isLoading == value)
                {
                    return;
                }

                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            private set
            {
                if (_errorMessage == value)
                {
                    return;
                }

                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public async Task LoadGoodsAsync(CancellationToken cancellationToken = default)
        {
            if (IsLoading)
            {
                return;
            }

            try
            {
                IsLoading = true;
                ErrorMessage = null;

                IReadOnlyCollection<GoodsDto> goods =
                    await _applicationService.GetGoodsAsync(cancellationToken);

                View.Clear();

                foreach (GoodsDto good in goods)
                {
                    View.Add(good);
                }
            }
            catch (OperationCanceledException)
            {
                // L'opération a été annulée volontairement.
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
