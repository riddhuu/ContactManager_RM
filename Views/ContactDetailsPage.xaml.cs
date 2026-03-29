using ContactManager.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ContactManager.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage()
    {
        InitializeComponent();
        BindingContext = Application.Current?.Handler?.MauiContext?.Services.GetService<ContactsViewModel>();
    }
}
