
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
    public class PersonsSorterService : IPersonsSorterService
    {
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsGetterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;
        public PersonsSorterService(IPersonsRepository personsDbContext,
            ILogger<PersonsGetterService> logger,
            IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsDbContext;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }
        public async Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortedBy, SortedOrderOptions sortOrder)
        {
            _logger.LogInformation("GetSortedPersons of personsService");

            if (string.IsNullOrEmpty(sortedBy))
            {
                return allPersons;
            }
            List<PersonResponse> sortedPersons = (sortedBy, sortOrder) switch
            {
                (nameof(PersonResponse.PersonName), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.PersonName,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.PersonName), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.PersonName,
                StringComparer.OrdinalIgnoreCase).ToList(),
                (nameof(PersonResponse.Email), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.Email,
                StringComparer.OrdinalIgnoreCase).ToList(),
                (nameof(PersonResponse.Email), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.Email,
                StringComparer.OrdinalIgnoreCase).ToList(),


                (nameof(PersonResponse.DateOfBirth), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.DateOfBirth).ToList(),
                (nameof(PersonResponse.DateOfBirth), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.DateOfBirth).ToList(),


                (nameof(PersonResponse.Age), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.Age).ToList(),
                (nameof(PersonResponse.Age), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.Age).ToList(),


                (nameof(PersonResponse.Gender), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.Gender).ToList(),
                (nameof(PersonResponse.Gender), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.Gender).ToList(),


                (nameof(PersonResponse.Country), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.Country,
                StringComparer.OrdinalIgnoreCase).ToList(),
                (nameof(PersonResponse.Country), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.Gender,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Address), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.Address,
                StringComparer.OrdinalIgnoreCase).ToList(),
                (nameof(PersonResponse.Address), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.Address,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.ReceiveNewsLetter), SortedOrderOptions.DESC)
                => allPersons.OrderByDescending(temp => temp.ReceiveNewsLetter).ToList(),
                (nameof(PersonResponse.ReceiveNewsLetter), SortedOrderOptions.ASC)
                => allPersons.OrderBy(temp => temp.ReceiveNewsLetter).ToList(),

                _ => allPersons
            };

            return sortedPersons;
        }
    }
}
