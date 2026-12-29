using FitAgent.Models;
using FitAgent.Services;
using FitAgent.ViewModels;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace FitAgent.Views;

public partial class UserProfile : ContentPage, IQueryAttributable
{
    private bool _isChoosingPhoto;
    private User? _receivedUser;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // A supplied user must belong to the current signed-in session.
        _receivedUser = query.TryGetValue("user", out var value)
            && value is User user && ReferenceEquals(user, UserSession.CurrentUser)
            ? user : null;
        query.Remove("user");
    }

    public UserProfile()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_isChoosingPhoto) return;
        var user = _receivedUser ?? UserSession.CurrentUser;
        if (user == null || !ReferenceEquals(user, UserSession.CurrentUser))
        {
            BindingContext = null;
            AppNavigation.SignOut();
            return;
        }

        // Shell reuses pages; load the currently signed-in user on each visit.
        BindingContext = new UserProfileViewModel(user, Navigation);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (!_isChoosingPhoto)
        {
            BindingContext = null;
            _receivedUser = null;
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is UserProfileViewModel viewModel && !_isChoosingPhoto)
        {
            viewModel.NavigateHomeCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }

    // Native camera/gallery windows may hide the page without leaving the profile.
    private async void GetImage(object? sender, EventArgs e)
    {
        if (_isChoosingPhoto) return;
        _isChoosingPhoto = true;
        ProfilePhotoButton.IsEnabled = false;
        try
        {
            await GetImageCoreAsync();
        }
        finally
        {
            _isChoosingPhoto = false;
            ProfilePhotoButton.IsEnabled = true;
        }
    }

    private async Task GetImageCoreAsync()
    {
        if (BindingContext is not UserProfileViewModel viewModel)
            return;

        string? action = await DisplayActionSheetAsync(
            "Profile Photo",
            "Cancel",
            string.IsNullOrEmpty(viewModel.UserImageBase64) ? null : "Remove Photo",
            "Take Photo",
            "Choose from Gallery");

        if (action is null or "Cancel")
            return;

        if (action == "Remove Photo")
        {
            viewModel.UserImageBase64 = null;
            return;
        }

        // Get permission before performing the action, as in the lesson.
        var hasPermission = await RequestCameraPermissionAsync();
        if (!hasPermission)
        {
            await Toast.Make(
                "Camera and Gallery permissions are required to change a photo! The App will not work properly!",
                ToastDuration.Short, 14).Show();
            return;
        }

        switch (action)
        {
            case "Take Photo":
                await TakePhotoAsync();
                break;

            case "Choose from Gallery":
                await SelectPhotoAsync();
                break;

            default:
                await Toast.Make("Unknown action", ToastDuration.Short, 14).Show();
                break;
        }
    }

    private async Task SelectPhotoAsync()
    {
        try
        {
            // Keep the single-photo API used in the lesson.
#pragma warning disable CS0618
            var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Choose a photo"
            });
#pragma warning restore CS0618

            if (result != null)
            {
                using var stream = await result.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                ((UserProfileViewModel)BindingContext).UserImageBase64 = Convert.ToBase64String(imageBytes);
            }
        }
        catch (Exception ex)
        {
            if (ex is TaskCanceledException)
            {
                await Toast.Make("Photo selection canceled.", ToastDuration.Short, 14).Show();
            }
            else
            {
                await Toast.Make($"Error selecting photo: {ex.Message}", ToastDuration.Short, 14).Show();
            }
        }
    }

    private async Task TakePhotoAsync()
    {
        try
        {
            string? base64 = await CaptureImageAsBase64Async();
            if (!string.IsNullOrEmpty(base64))
            {
                ((UserProfileViewModel)BindingContext).UserImageBase64 = base64;
            }
        }
        catch (Exception ex)
        {
            await Toast.Make($"Error taking photo: {ex.Message}", ToastDuration.Short, 14).Show();
        }
    }

    public async Task<string?> CaptureImageAsBase64Async()
    {
        if (MediaPicker.IsCaptureSupported)
        {
            var photo = await MediaPicker.CapturePhotoAsync();
            if (photo != null)
            {
                using var stream = await photo.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                return Convert.ToBase64String(imageBytes);
            }

            return null;
        }

        await Toast.Make("Camera is not supported on this device.", ToastDuration.Short, 14).Show();
        return null;
    }


    public async Task<bool> RequestCameraPermissionAsync()
    {
#if ANDROID
        var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
        var storageReadStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
        var storageWriteStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

        if (cameraStatus != PermissionStatus.Granted)
            cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();

        if (storageReadStatus != PermissionStatus.Granted)
            storageReadStatus = await Permissions.RequestAsync<Permissions.StorageRead>();

        if (storageWriteStatus != PermissionStatus.Granted)
            storageWriteStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();

        return cameraStatus == PermissionStatus.Granted &&
            storageReadStatus == PermissionStatus.Granted &&
            storageWriteStatus == PermissionStatus.Granted;
#else
        // MAUI's camera and storage permission requests are Android-specific here.
        await Task.CompletedTask;
        return true;
#endif
    }
}
