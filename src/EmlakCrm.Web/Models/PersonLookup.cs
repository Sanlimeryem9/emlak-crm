using EmlakCrm.Data;
using EmlakCrm.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Models;

public static class PersonLookup
{
    // One phone number = one person in the office.
    public static async Task<Person> FindOrCreateAsync(AppDbContext db, int officeId, string name, string phone)
    {
        phone = phone.Trim();
        var person = await db.People.FirstOrDefaultAsync(p => p.OfficeId == officeId && p.Phone == phone);
        if (person is not null) return person;

        person = new Person { OfficeId = officeId, FullName = name.Trim(), Phone = phone };
        db.People.Add(person);
        return person;
    }
}
