using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.ViewModels;

/// <summary>Ports `src/screens/NotificationsScreen.tsx` + `NotificationsContext.tsx`.</summary>
public partial class NotificationsViewModel : ObservableObject, IDisposable
{
    private readonly NotificationStore _store;
    private readonly PushNotificationService _push;
    private readonly Action _onNotificationsChanged;

    public NotificationsViewModel(NotificationStore store, PushNotificationService push)
    {
        _store = store;
        _push = push;
        notificationsEnabled = push.UserEnabled;
        _onNotificationsChanged = () => _ = RefreshAsync();
        _push.NotificationsChanged += _onNotificationsChanged;
    }

    public void Dispose() => _push.NotificationsChanged -= _onNotificationsChanged;

    public ObservableCollection<StoredNotification> Notifications { get; } = new();

    [ObservableProperty]
    private bool isLoading = true;

    [ObservableProperty]
    private int unreadCount;

    [ObservableProperty]
    private bool hasNotifications;

    [ObservableProperty]
    private bool settingsVisible;

    [ObservableProperty]
    private bool notificationsEnabled;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsLoading = true;
        try
        {
            var all = await _store.GetAllAsync();
            Notifications.Clear();
            foreach (var notification in all)
                Notifications.Add(notification);
            UnreadCount = all.Count(n => !n.IsRead);
            HasNotifications = all.Count > 0;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task MarkReadAsync(StoredNotification? notification)
    {
        if (notification is null)
            return;

        await _store.MarkReadAsync(notification.Id);
        await RefreshAsync();
        _push.NotifyRefresh();
    }

    [RelayCommand]
    private async Task MarkAllReadAsync()
    {
        await _store.MarkAllReadAsync();
        await RefreshAsync();
        _push.NotifyRefresh();
    }

    [RelayCommand]
    private async Task ClearAllAsync()
    {
        await _store.ClearAsync();
        await RefreshAsync();
        _push.NotifyRefresh();
    }

    [RelayCommand]
    private void OpenSettings() => SettingsVisible = true;

    [RelayCommand]
    private void CloseSettings() => SettingsVisible = false;

    partial void OnNotificationsEnabledChanged(bool value)
    {
        _push.SetUserEnabled(value);
    }
}
