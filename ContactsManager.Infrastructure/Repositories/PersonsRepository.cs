using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RepositoryContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class PersonsRepository : RepositoryContracts.IPersonsRepository
    {
        private readonly Entities.ApplicationDbContext _db;
        private readonly ILogger<PersonsRepository> _logger;
        public PersonsRepository(Entities.ApplicationDbContext db,
            ILogger<PersonsRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<Person> AddPerson(Person person)
        {
            _db.Persons.Add(person);
            await _db.SaveChangesAsync();
            return person;
        }

        public async Task<bool> DeletePersonByPersonID(Guid personID)
        {
            var person = await _db.Persons
                .AsNoTracking()
                .FirstOrDefaultAsync(temp => temp.PersonID == personID);

            if(person == null)
            {
                return false;
            }
            _db.Persons.Remove(person);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<List<Person>> GetAllPersons()
        {
            return await _db.Persons.Include("Country").ToListAsync();
        }

        public async Task<List<Person>> GetFilteredPersons(Expression<Func<Person, bool>> predicate)
        {
            _logger.LogInformation("GetFilteredPersons of personsRepository");

            return await _db.Persons.Include("Country").Where(predicate).ToListAsync();
        }

        public async Task<Person?> GetPersonByPersonID(Guid personID)
        {
            return await _db.Persons.Include("Country")
                .Where(temp => temp.PersonID == personID)
                .FirstOrDefaultAsync();
        }

        public async Task<Person> UpdatePerson(Person person)
        {
            Person? matching_person = await _db
                .Persons
                .FirstOrDefaultAsync(temp => temp.PersonID == person.PersonID);
            if(matching_person == null)
            {
                return person;
            }
            matching_person.PersonName = person.PersonName;
            matching_person.Email = person.Email;
            matching_person.DateOfBirth = person.DateOfBirth;
            matching_person.Gender = person.Gender;
            matching_person.Address = person.Address;
            matching_person.TIN = person.TIN;
            matching_person.ReceiveNewsLetter = person.ReceiveNewsLetter;

            await _db.SaveChangesAsync();

            return matching_person;
        }
    }
}
