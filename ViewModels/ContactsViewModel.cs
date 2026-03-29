using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactManager.Models;
using ContactManager.Views;
using ContactModel = ContactManager.Models.Contact;

namespace ContactManager.ViewModels
{
    public partial class ContactsViewModel : ObservableObject
    {
        public ObservableCollection<ContactModel> Contacts { get; } = new();

        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string phoneNumber = "";

        [ObservableProperty]
        private string description = "";

        [ObservableProperty]
        private ContactModel? selectedContact;

        [ObservableProperty]
        private bool isEditing;

        [RelayCommand]
        private async Task SaveContact()
        {
            if (SelectedContact is null)
            {
                Contacts.Add(new ContactModel
                {
                    Name = Name,
                    Email = Email,
                    PhoneNumber = PhoneNumber,
                    Description = Description
                });
            }
            else
            {
                SelectedContact.Name = Name;
                SelectedContact.Email = Email;
                SelectedContact.PhoneNumber = PhoneNumber;
                SelectedContact.Description = Description;
                OnPropertyChanged(nameof(Contacts));
            }

            ClearForm();
            await Shell.Current.GoToAsync("//ContactsPage");
        }

        [RelayCommand]
        private async Task OpenDetails(ContactModel contact)
        {
            SelectedContact = contact;
            Name = contact.Name;
            Email = contact.Email;
            PhoneNumber = contact.PhoneNumber;
            Description = contact.Description;
            await Shell.Current.GoToAsync(nameof(ContactDetailsPage));
        }

        [RelayCommand]
        private async Task GoToAddPage()
        {
            ClearForm();
            SelectedContact = null;
            await Shell.Current.GoToAsync("//AddContactPage");
        }

        [RelayCommand]
        private async Task BackToContacts()
        {
            await Shell.Current.GoToAsync("//ContactsPage");
        }

        [RelayCommand]
        private void EnableEdit()
        {
            IsEditing = true;
        }

        private void ClearForm()
        {
            Name = "";
            Email = "";
            PhoneNumber = "";
            Description = "";
            IsEditing = false;
        }
    }
}
