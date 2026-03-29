using ContactManager.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ContactManager.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage()
    {
        InitializeComponent();
        BindingContext = Application.Current?.Handler?.MauiContext?.Services.GetService<ContactsViewModel>();
    }
}
