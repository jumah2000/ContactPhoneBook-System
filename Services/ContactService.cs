using System.Text.RegularExpressions;
using Contact_Phone_Book_System.Data;
using Contact_Phone_Book_System.Models;

namespace Contact_Phone_Book_System.Services;

public class ContactService
{
    //  VALIDATION METHODS
    // These methods  check if the user input is correct before saving anything and Checking that phone number is exactly 11 digits
    
    private bool IsValidPhone(string phone) => Regex.IsMatch(phone ?? "", @"^\d{11}$");

    //  its Ensures the name is not empty, null, or just spaces
    private bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name);

    // ADD CONTACT
    // Adds a new contact only if the phone and name are valid and Also prevents duplicate phone numbers (since phone is the key)
    public bool AddContact(string phone, string name)
    {
        if (!IsValidPhone(phone) || !IsValidName(name))
            return false;

        if (DataStore.Contacts.ContainsKey(phone))
            return false;

        DataStore.Contacts.Add(phone, name);
        return true;
    }

    // UPDATE CONTACT
    // Updates the name of an existing contact and Only works if the phone exists and the new name is valid
    public bool UpdateContact(string phone, string newName)
    {
        if (!IsValidPhone(phone) || !IsValidName(newName))
            return false;

        if (!DataStore.Contacts.ContainsKey(phone))
            return false;

        DataStore.Contacts[phone] = newName;
        return true;
    }

    // DELETE CONTACT
    // Removes a contact using the phone number, Returns true if deletion was successful
    public bool DeleteContact(string phone) => DataStore.Contacts.Remove(phone);

    // VIEW ALL CONTACTS
    // Converts the dictionary into a list of Contact objects for easy display
    public List<Contact> GetAllContacts()
    {
        return DataStore.Contacts.Select(c => new Contact
            {
                PhoneNumber = c.Key,
                Name = c.Value
            })
            .ToList();
    }

    // SEARCH BY PHONE
    // Finds a single contact using the exact phone number
    public Contact SearchByPhone(string phone)
    {
        return DataStore.Contacts.Where(c => c.Key == phone).Select(c => new Contact
            {
                PhoneNumber = c.Key,
                Name = c.Value
            })
            .FirstOrDefault();
    }

    // SEARCH BY NAME
    // Finds contacts whose names contain the search text (not case-sensitive)
    public List<Contact> SearchByName(string name)
    {
        return DataStore.Contacts.Where(c => c.Value.ToLower().Contains(name.ToLower()))
            .Select(c => new Contact
            {
                PhoneNumber = c.Key,
                Name = c.Value
            })
            .ToList();
    }

    // SORT BY PHONE
    // Returns contacts ordered by phone number (ascending)
    public List<Contact> SortByPhone()
    {
        return DataStore.Contacts.OrderBy(c => c.Key).Select(c => new Contact
            {
                PhoneNumber = c.Key,
                Name = c.Value
            })
            .ToList();
    }

    // SORT BY NAME
    // Returns contacts ordered alphabetically by name
    public List<Contact> SortByName()
    {
        return DataStore.Contacts.OrderBy(c => c.Value).Select(c => new Contact
            {
                PhoneNumber = c.Key,
                Name = c.Value
            })
            .ToList();
    }

    // DATA PROJECTION
    // Returns only the names (useful if you don’t need full contact details)
    public List<string> GetAllNames() => DataStore.Contacts.Select(c => c.Value).ToList();

    // COUNT SUMMARY
    // Returns total number of contacts stored
    public int GetCount() => DataStore.Contacts.Count;

    // AREA CODE CHECK
    // Checks if any contact exists with a specific prefix (e.g., 080, 070). Uses LINQ instead of looping manually
    public bool ExistsByAreaCode(string areaCode) => DataStore.Contacts.Keys.Any(p => p.StartsWith(areaCode));
}