using Contact_Phone_Book_System.Services;

namespace Contact_Phone_Book_System.DisplayHandler;

public static class ContactDisplay
{
    private static ContactService _service = new ContactService();

    //   MAIN MENU
    // Handles all user interaction and routes actions to the service layer
    public static void Display()
    {
        while (true)
        {
            Console.WriteLine("\n===== CONTACT PHONE BOOK SYSTEM =====");
            Console.WriteLine("1. View All Contacts");
            Console.WriteLine("2. Add Contact");
            Console.WriteLine("3. Update Contact");
            Console.WriteLine("4. Delete Contact");
            Console.WriteLine("5. Search Contact by Phone");
            Console.WriteLine("6. Search Contact by Name");
            Console.WriteLine("7. Sort Contacts (by Phone Number)");
            Console.WriteLine("8. Sort Contacts (by Name)");
            Console.WriteLine("9. Exit");

            Console.Write("Select Option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewAll();
                    break;
                case "2": Add(); 
                    break;
                case "3": Update(); 
                    break;
                case "4": Delete();
                    break;
                case "5": SearchByPhone();
                    break;
                case "6": SearchByName(); 
                    break;
                case "7": SortByPhone();
                    break;
                case "8": SortByName();
                    break;
                case "9":
                    return;
                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }
        }
    }

    // VIEW ALL CONTACTS
    private static void ViewAll()
    {
        var contacts = _service.GetAllContacts();

        Console.WriteLine("\n---- CONTACT LIST ----");
        foreach (var c in contacts)
        {
            Console.WriteLine($"{c.PhoneNumber} - {c.Name}");
        }
    }

    // ADD CONTACT
    private static void Add()
    {
        Console.Write("Enter Phone Number: ");
        var phone = Console.ReadLine();

        Console.Write("Enter Name: ");
        var name = Console.ReadLine();

        var result = _service.AddContact(phone, name);

        if (result)
        {
            Console.WriteLine("Contact added successfully!");
        }
        else
        {
            Console.WriteLine("Failed to add contact.");
        }
    }

    // UPDATE CONTACT
    private static void Update()
    {
        Console.Write("Enter Phone Number: ");
        var phone = Console.ReadLine();

        Console.Write("Enter New Name: ");
        var name = Console.ReadLine();

        var result = _service.UpdateContact(phone, name);

        if (result)
        {
            Console.WriteLine("Contact updated successfully!");
        }
        else
        {
            Console.WriteLine("Update failed.");
        }
    }

    // DELETE CONTACT
    private static void Delete()
    {
        Console.Write("Enter Phone Number: ");
        var phone = Console.ReadLine();

        var result = _service.DeleteContact(phone);

        if (result)
        {
            Console.WriteLine("Contact deleted successfully!");
        }
        else
        {
            Console.WriteLine("Contact not found.");
        }
    }

    // SEARCH BY PHONE
    private static void SearchByPhone()
    {
        Console.Write("Enter Phone Number: ");
        var phone = Console.ReadLine();

        var contact = _service.SearchByPhone(phone);

        if (contact == null)
        {
            Console.WriteLine("Contact not found.");
        }
        else
        {
            Console.WriteLine($"{contact.PhoneNumber} - {contact.Name}");
        }
    }

    // SEARCH BY NAME
    private static void SearchByName()
    {
        Console.Write("Enter Name: ");
        var name = Console.ReadLine();

        var results = _service.SearchByName(name);

        if (!results.Any())
        {
            Console.WriteLine("No contacts found.");
            return;
        }

        foreach (var c in results)
        {
            Console.WriteLine($"{c.PhoneNumber} - {c.Name}");
        }
    }

    // SORT BY PHONE
    private static void SortByPhone()
    {
        var contacts = _service.SortByPhone();

        foreach (var c in contacts)
        {
            Console.WriteLine($"{c.PhoneNumber} - {c.Name}");
        }
    }

    // SORT BY NAME
    private static void SortByName()
    {
        var contacts = _service.SortByName();

        foreach (var c in contacts)
        {
            Console.WriteLine($"{c.PhoneNumber} - {c.Name}");
        }
    }
}