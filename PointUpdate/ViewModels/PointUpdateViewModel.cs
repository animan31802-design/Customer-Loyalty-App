using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android;
using Android.Content.PM;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PointUpdate.Models;
using PointUpdate.Services;

namespace PointUpdate.ViewModels
{
    public partial class PointUpdateViewModel : ObservableObject
    {
        private List<PersonInfo> allContacts = new();

        [ObservableProperty]
        private ObservableCollection<PersonInfo> filteredContacts = new();

        [ObservableProperty]
        private string searchText;

        [ObservableProperty]
        private string selectedContactName;

        [ObservableProperty]
        private string selectedContactPoints;

        [ObservableProperty]
        private string inputPoints;

        [ObservableProperty]
        private bool isContactSelected;

        [ObservableProperty]
        private bool isDeductPointsSelected;

        [ObservableProperty]
        private bool isSync;

        [ObservableProperty]
        private PersonInfo selectedContact;

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public async Task InitializeAsync()
        {
            await LoadContacts();
        }
        private async Task<bool> RequestContactsPermissionAsync()
        {
            var activity = Platform.CurrentActivity;
            if (ContextCompat.CheckSelfPermission(activity, Manifest.Permission.ReadContacts) != Permission.Granted)
            {
                ActivityCompat.RequestPermissions(activity, new[] { Manifest.Permission.ReadContacts }, 0);
                await Task.Delay(10000); // slight delay for permission callback
                return ContextCompat.CheckSelfPermission(activity, Manifest.Permission.ReadContacts) == Permission.Granted;
            }
            return true;
        }
        private async Task LoadContacts()
        {
            allContacts = await ContactDatabase.GetContactsAsync();
            FilterContacts();
            //DbContacts.Clear();
            //foreach (var contact in contacts)
            //{
            //    DbContacts.Add(contact);
            //}
        }
        partial void OnSearchTextChanged(string value)
        {
            FilterContacts();
        }
        partial void OnSelectedContactChanged(PersonInfo value)
        {
            if (value != null)
            {
                SearchText = value.ContactNumber;
                SelectedContactName = value.Name;
                SelectedContactPoints = $"Points: {value.Points}";
                IsContactSelected = true;
                IsDeductPointsSelected = false;

                // Optional: Clear selection to allow re-tap
                SelectedContact = null;
            }
        }

        private void FilterContacts()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredContacts.Clear();
                IsContactSelected = false;
                IsDeductPointsSelected = false;
                IsSync = false;
                return;
            }
            IsSync = SearchText.Length == 5 && SearchText.Equals("12345");

            var matching = allContacts
                            .Where(c => c.ContactNumber.Contains(SearchText) || c.Name.Contains(SearchText))
                            .Take(10)
                            .OrderBy(c => c.Name)
                            .ToList();

            FilteredContacts.Clear();
            foreach (var contact in matching)
                FilteredContacts.Add(contact);

            // If full 10 digits match
            if (SearchText.Length == 10)
            {
                var exact = allContacts.FirstOrDefault(c => c.ContactNumber == SearchText);
                if (exact != null)
                {
                    SelectedContactName = exact.Name;
                    SelectedContactPoints = $"Points: {exact.Points}";
                    IsContactSelected = true;
                    IsDeductPointsSelected = false;
                }
                else
                {
                    SelectedContactName = "No Match";
                    SelectedContactPoints = "";
                    IsContactSelected = false;
                    IsDeductPointsSelected = false;
                }
            }
            else
            {
                SelectedContactName = "";
                SelectedContactPoints = "";
                IsContactSelected = false;
            }
        }

        [RelayCommand]
        public async Task SyncAllContacts()
        {
            if (IsBusy) return; // prevent double click
            IsBusy = true;

            try
            {
                if (await RequestContactsPermissionAsync())
                {
                    var contactsToSave = new List<PersonInfo>();

                    var existing = await ContactDatabase.GetContactsAsync();
                    var existingNumbers = existing.Select(c => c.ContactNumber).ToHashSet();

                    var uri = Android.Provider.ContactsContract.CommonDataKinds.Phone.ContentUri;
                    string[] projection = {
                                    Android.Provider.ContactsContract.Contacts.InterfaceConsts.DisplayName,
                                    Android.Provider.ContactsContract.CommonDataKinds.Phone.Number
                                  };

                    var cursor = Android.App.Application.Context.ContentResolver.Query(uri, projection, null, null, null);

                    if (cursor.MoveToFirst())
                    {
                        do
                        {
                            string name = cursor.GetString(cursor.GetColumnIndex(projection[0]));
                            string rawNumber = cursor.GetString(cursor.GetColumnIndex(projection[1]));
                            string digitsOnly = new string(rawNumber.Where(char.IsDigit).ToArray());
                            string number = digitsOnly.Length >= 10 ? digitsOnly.Substring(digitsOnly.Length - 10) : null;

                            if (!string.IsNullOrEmpty(number) && !existingNumbers.Contains(number))
                            {
                                contactsToSave.Add(new PersonInfo
                                {
                                    Name = name,
                                    ContactNumber = number,
                                    Points = 0,
                                    EncryptedContactNumber = ContactEncryptor.Encrypt(number)
                                });

                                existingNumbers.Add(number); // no duplicate
                            }
                        } while (cursor.MoveToNext());
                    }
                    cursor.Close();

                    if (contactsToSave.Any())
                    {
                        await ContactDatabase.SaveContactsBatchAsync(contactsToSave);
                        await LoadContacts();
                    }
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Permission Denied", "Cannot access contacts", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task SubmitPoints()
        {
            if (string.IsNullOrWhiteSpace(SearchText) || SearchText.Length != 10)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid 10-digit mobile number.", "OK");
                return;
            }

            if (!int.TryParse(InputPoints, out int points))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid number for points.", "OK");
                return;
            }

            if (points < 50)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please Purchase more than ₹50 Rupess.", "OK");
                return;
            }

            var contact = allContacts.FirstOrDefault(c => c.ContactNumber == SearchText);
            if (contact != null)
            {
                int pointsToAdd = (int)points / 50;
                contact.Points += pointsToAdd;
                await ContactDatabase.UpdateContactAsync(contact);

                // Log the points history
                var historyEntry = new PointsHistory
                {
                    EncryptedContactNumber = ContactEncryptor.Encrypt(contact.ContactNumber),
                    Action = "Add",
                    PointsChanged = pointsToAdd,
                    NewTotalPoints = contact.Points,
                    Timestamp = DateTime.Now,
                    IsSynced = false // Set to false initially
                };
                await ContactDatabase.InsertHistoryEntryAsync(historyEntry);

                await Application.Current.MainPage.DisplayAlert("Success", "Points updated successfully!", "OK");

                await LoadContacts(); // Refresh
                var temp = searchText;
                SearchText = "";
                InputPoints = "";
                SearchText = temp;
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Contact not found.", "OK");
            }
        }

        [RelayCommand]
        private async Task ReducePoints()
        {
            IsDeductPointsSelected = !IsDeductPointsSelected;
        }

        [RelayCommand]
        private async Task QuickDeduct(object parameter)
        {
            var contact = allContacts.FirstOrDefault(c => c.ContactNumber == SearchText);
            if (contact == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please select a contact first.", "OK");
                return;
            }

            if (parameter == null || !int.TryParse(parameter.ToString(), out int points))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Invalid points parameter.", "OK");
                return;
            }

            bool isConfirmed = await Application.Current.MainPage.DisplayAlert(
                "Confirm",
                $"Are you sure you want to deduct {points} points?",
                "Yes",
                "No");

            if (isConfirmed)
            {
                if(contact.Points < points)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Insufficient points to deduct.", "OK");
                    return;
                }
                contact.Points -= points;
                await ContactDatabase.UpdateContactAsync(contact);

                // Log the points history
                var historyEntry = new PointsHistory
                {
                    EncryptedContactNumber = ContactEncryptor.Encrypt(contact.ContactNumber),
                    Action = "Deduct",
                    PointsChanged = -points,
                    NewTotalPoints = contact.Points,
                    Timestamp = DateTime.Now,
                    IsSynced = false // Set to false initially
                };
                await ContactDatabase.InsertHistoryEntryAsync(historyEntry);

                await Application.Current.MainPage.DisplayAlert("Success", $"{points} points deducted.", "OK");

                await LoadContacts(); // Refresh
                var temp = searchText;
                SearchText = "";
                InputPoints = "";
                SearchText = temp;                
            }
        }

    }
    public class InverseBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool boolean ? !boolean : false;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool boolean ? !boolean : false;
    }

}