
// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 13, 2026
// Purpose: Stores employee contact details.
// Demonstrates composition and encapsulation.

public class ContactInformation
{
    private string _phone = "";
    private string _email = "";

    public string Phone
    {
        get => _phone;
        set => _phone = value?.Trim() ?? "";
    }

    public string Email
    {
        get => _email;
        set => _email = value?.Trim() ?? "";
    }

    // DEFAULT CONSTRUCTOR
    public ContactInformation()
    {
    }

    // PARAMETERIZED CONSTRUCTOR
    public ContactInformation(string phone, string email)
    {
        Phone = phone;
        Email = email;
    }
}
