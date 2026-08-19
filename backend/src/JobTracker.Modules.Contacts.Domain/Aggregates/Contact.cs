using JobTracker.Shared.Primitives;
using JobTracker.Shared.Results;

namespace JobTracker.Modules.Contacts.Domain.Aggregates;

public sealed class Contact : AggregateRoot<Guid>
{
    private Contact()
    {
        FullName = null!;
        Email = null!;
        Phone = null!;
    }

    private Contact(
        Guid id,
        Guid organizationId,
        string fullName,
        string email,
        string phone)
    {
        Id = id;
        OrganizationId = organizationId;
        FullName = fullName;
        Email = email;
        Phone = phone;
        IsArchived = false;
    }

    public Guid OrganizationId { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public bool IsArchived { get; private set; }

    public static Result<Contact> Create(
        string fullName,
        string email,
        string phone,
        Guid organizationId)
    {
        if (organizationId == Guid.Empty)
        {
            return Result.Failure<Contact>(Error.Validation("Organization is required."));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return Result.Failure<Contact>(Error.Validation("Full name is required."));
        }

        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
        {
            return Result.Failure<Contact>(Error.Validation("A valid email is required."));
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            return Result.Failure<Contact>(Error.Validation("Phone is required."));
        }

        var contact = new Contact(
            Guid.NewGuid(),
            organizationId,
            fullName.Trim(),
            email.Trim(),
            phone.Trim());

        return Result.Success(contact);
    }

    private static bool IsValidEmail(string email)
    {
        var trimmed = email.Trim();
        var at = trimmed.IndexOf('@');
        return at > 0 && at < trimmed.Length - 1 && trimmed.IndexOf('@', at + 1) < 0;
    }
}
