
using CsvHelper;
using CsvHelper.Configuration;
using Entities;
using Exceptions;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using RepositoryContracts;
using Serilog;
using SerilogTimings;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Services
{
    public class PersonsUpdaterService : IPersonsUpdaterService
    {
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsGetterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;
        public PersonsUpdaterService(IPersonsRepository personsDbContext,
            ILogger<PersonsGetterService> logger,
            IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsDbContext;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }
        public async Task<PersonResponse> updatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            if (personUpdateRequest == null) { 
                throw new ArgumentNullException(nameof(Person));
            }

            ValidationHelper.ModelValidation(personUpdateRequest);

            Person? matching_person = await _personsRepository
                .GetPersonByPersonID(personUpdateRequest.PersonID);

            if (string.IsNullOrEmpty( matching_person?.PersonName))
            {
                throw new InvalidPersonIDException("Given person id does not exist");
            }

            matching_person.PersonName = personUpdateRequest.PersonName;
            matching_person.Email = personUpdateRequest.Email;
            matching_person.Address = personUpdateRequest.Address;
            matching_person.Gender = personUpdateRequest.Gender.ToString();
            matching_person.DateOfBirth = personUpdateRequest.DateOfBirth;
            matching_person.ReceiveNewsLetter = personUpdateRequest.ReceiveNewsLetter;
            matching_person.Address = personUpdateRequest.Address;
            matching_person.CountryID = personUpdateRequest.CountryID;

            await _personsRepository.UpdatePerson(matching_person);
            return matching_person.ToPersonResponse();
        }
    }
}
