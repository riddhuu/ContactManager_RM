using ContactManager.ViewModels;
using ContactManager.Models;
using Microsoft.Extensions.DependencyInjection;
using ContactModel = ContactManager.Models.Contact;

namespace ContactManager.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        BindingContext = Application.Current?.Handler?.MauiContext?.Services.GetService<ContactsViewModel>();
    }

    private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is ContactModel contact &&
            BindingContext is ContactsViewModel vm)
        {
            await vm.OpenDetailsCommand.ExecuteAsync(contact);
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}