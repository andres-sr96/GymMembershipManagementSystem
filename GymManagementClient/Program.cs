using GymManagementClient;
using GymManagementClient.Models;

string baseUrl = args.Length > 0 ? args[0] : "https://localhost:7201/";

if (!baseUrl.EndsWith("/"))
    baseUrl += "/";

using var http = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

var api = new GymApiClient(http);

bool exit = false;

while (!exit)
{
    Console.Clear();
    Console.WriteLine("GYM MEMBERSHIP MANAGEMENT\n");
    Console.WriteLine("1. List all members");
    Console.WriteLine("2. Find member by ID");
    Console.WriteLine("3. Create a member");
    Console.WriteLine("4. Update a member");
    Console.WriteLine("5. Delete a member");
    Console.WriteLine("6. Exit\n");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await ListMembers();
                break;

            case "2":
                await FindMember();
                break;

            case "3":
                await CreateMember();
                break;

            case "4":
                await UpdateMember();
                break;

            case "5":
                await DeleteMember();
                break;

            case "6":
                exit = true;
                Console.WriteLine("Goodbye!");
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (ApiException ex)
    {
        Console.WriteLine($"\nAPI Error: {ex.Message}");
        Console.WriteLine(ex.ResponseBody);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
    }

    if (!exit)
    {
        Console.WriteLine("\nPress Enter to return to the menu...");
        Console.ReadLine();
    }
}

// LIST ALL MEMBERS
async Task ListMembers()
{
    Console.Clear();
    Console.WriteLine("ALL MEMBERS\n");

    var members = await api.GetAllAsync();

    if (members.Count == 0)
    {
        Console.WriteLine("No members found.");
        return;
    }

    foreach (var member in members)
    {
        DisplayMember(member);
    }

    Console.WriteLine($"\nTotal members: {members.Count}");
}

// FIND MEMBER
async Task FindMember()
{
    Console.Clear();
    Console.WriteLine("FIND MEMBER\n");

    int id = ReadInt("Enter Member ID: ");

    var member = await api.GetByIdAsync(id);

    if (member == null)
    {
        Console.WriteLine("\nMember not found.");
        return;
    }

    Console.WriteLine("\nMember found:\n");
    DisplayMember(member);
}

// CREATE MEMBER
async Task CreateMember()
{
    Console.Clear();
    Console.WriteLine("CREATE MEMBER\n");

    var member = new Member();

    member.FirstName = ReadText("Enter First Name: ");
    member.LastName = ReadText("Enter Last Name: ");
    member.Age = ReadAge();
    member.Email = ReadText("Enter Email: ");

    DisplayMembershipOptions();

    member.MembershipId = ReadMembershipId();

    var createdMember = await api.CreateAsync(member);

    Console.WriteLine("\nMember created successfully!\n");
    DisplayMember(createdMember);
}

// UPDATE MEMBER
async Task UpdateMember()
{
    Console.Clear();
    Console.WriteLine("UPDATE MEMBER\n");

    int id = ReadInt("Enter Member ID to update: ");

    var existingMember = await api.GetByIdAsync(id);

    if (existingMember == null)
    {
        Console.WriteLine("\nMember not found.");
        return;
    }

    Console.WriteLine("\nCurrent member information:\n");
    DisplayMember(existingMember);

    Console.WriteLine("\nEnter the new information:\n");

    var updatedMember = new Member
    {
        MemberId = id,
        FirstName = ReadText("Enter First Name: "),
        LastName = ReadText("Enter Last Name: "),
        Age = ReadAge(),
        Email = ReadText("Enter Email: ")
    };

    DisplayMembershipOptions();

    updatedMember.MembershipId = ReadMembershipId();

    bool success = await api.UpdateAsync(id, updatedMember);

    if (success)
    {
        Console.WriteLine("\nMember updated successfully!");
    }
    else
    {
        Console.WriteLine("\nMember not found.");
    }
}

// DELETE MEMBER
async Task DeleteMember()
{
    Console.Clear();
    Console.WriteLine("DELETE MEMBER\n");

    int id = ReadInt("Enter Member ID to delete: ");

    var member = await api.GetByIdAsync(id);

    if (member == null)
    {
        Console.WriteLine("\nMember not found.");
        return;
    }

    Console.WriteLine("\nMember information:\n");
    DisplayMember(member);

    Console.Write("\nAre you sure you want to delete this member? (y/n): ");
    string? confirmation = Console.ReadLine();

    if (confirmation?.ToLower() != "y")
    {
        Console.WriteLine("\nDeletion cancelled.");
        return;
    }

    bool success = await api.DeleteAsync(id);

    if (success)
    {
        Console.WriteLine("\nMember deleted successfully!");
    }
    else
    {
        Console.WriteLine("\nMember not found.");
    }
}

// DISPLAY MEMBER INFORMATION
void DisplayMember(Member member)
{
    Console.WriteLine("\n---------------------------------");
    Console.WriteLine($"Member ID:       {member.MemberId}");
    Console.WriteLine($"First Name:      {member.FirstName}");
    Console.WriteLine($"Last Name:       {member.LastName}");
    Console.WriteLine($"Age:             {member.Age}");
    Console.WriteLine($"Email:           {member.Email}");
    Console.WriteLine($"Membership Tier: {GetMembershipTier(member.MembershipId)}");
    Console.WriteLine($"Membership ID:   {member.MembershipId}");
    Console.WriteLine("---------------------------------");
}

// MEMBERSHIP OPTIONS
void DisplayMembershipOptions()
{
    Console.WriteLine("\nAvailable Membership Tiers:\n");
    Console.WriteLine("1 - Bronze ($25/month)");
    Console.WriteLine("2 - Silver ($40/month)");
    Console.WriteLine("3 - Gold   ($60/month)\n");
}

int ReadMembershipId()
{
    while (true)
    {
        int id = ReadInt("Enter Membership ID (1-3): ");

        if (id >= 1 && id <= 3)
        {
            return id;
        }

        Console.WriteLine("Invalid Membership ID. Please enter 1, 2, or 3.");
    }
}

string GetMembershipTier(int membershipId)
{
    return membershipId switch
    {
        1 => "Bronze ($25/month)",
        2 => "Silver ($40/month)",
        3 => "Gold ($60/month)",
        _ => "Unknown"
    };
}

// INPUT HELPERS
string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Input cannot be empty.");
    }
}

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value))
        {
            return value;
        }
            
        Console.WriteLine("Please enter a valid number.");
    }
}

int ReadAge()
{
    while (true)
    {
        int age = ReadInt("Enter Age: ");

        if (age >= 18 && age <= 100)
        {
            return age;
        }
        
        Console.WriteLine("Age must be between 18 and 100. Please try again.");
    }
}