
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
    public class PersonsGetterService : IPersonsGetterService
    {
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsGetterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;
        public PersonsGetterService(IPersonsRepository personsDbContext,
            ILogger<PersonsGetterService> logger,
            IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsDbContext;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }



        public virtual async Task<List<PersonResponse>> GetAllPersons()
        {
            _logger.LogInformation("GetAllPersons of personsService");
            /*return _db.
                sp_GetAllPersons()
                .Select(temp => ConvertPersonToPersonResponse(temp)).ToList();*/

            var persons = await _personsRepository.GetAllPersons();
            return persons.Select(temp => temp.ToPersonResponse()).ToList();

        }

        public virtual async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
        {
            if(personID == null)
            {
                return null;
            }
            Person? person = await _personsRepository.GetPersonByPersonID(personID.Value);

            if (person == null) { return null; }

            return person.ToPersonResponse();
        }

        public virtual async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
        {
            _logger.LogInformation("GetFilteredPersons of personsService");
            List<Person> allPersons;
            using (Operation.Time("Time for filtered person from Database"))
            {
             allPersons = searchBy switch
            {
                nameof(PersonResponse.PersonName) =>
                       await _personsRepository.GetFilteredPersons(temp =>
                       temp.PersonName
                       .Contains(searchString)),
                nameof(PersonResponse.Email) =>
                        await _personsRepository.GetFilteredPersons(temp =>
                        temp.Email
                        .Contains(searchString)),

                nameof(PersonResponse.DateOfBirth) =>
                await _personsRepository.GetFilteredPersons(temp =>
                temp.DateOfBirth.Value.ToString("dd MM yyyy")
                .Contains(searchString)),

                nameof(PersonResponse.Gender) =>
                await _personsRepository.GetFilteredPersons(temp =>
                temp.Gender
                .Contains(searchString)),

                nameof(PersonResponse.CountryID) =>
               await _personsRepository.GetFilteredPersons(temp =>
               temp.Country.CountryName
               .Contains(searchString)),


                nameof(PersonResponse.Address) =>
                await _personsRepository.GetFilteredPersons(temp =>
                temp.Address
                .Contains(searchString)),

                _ => await _personsRepository.GetAllPersons()

            };
            }
            _diagnosticContext.Set("Persons", allPersons);
            return allPersons.Select(temp => temp.ToPersonResponse()).ToList();
        }

        public virtual async Task<MemoryStream> GetPersonCSV()
        {
            MemoryStream memoryStream = new MemoryStream();
            StreamWriter streamWriter = new StreamWriter(memoryStream);

            CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture); 
            CsvWriter csvWriter = new CsvWriter(
                streamWriter, 
                csvConfiguration);
            csvWriter.WriteField(nameof(PersonResponse.PersonName));
            csvWriter.WriteField(nameof(PersonResponse.Email));
            csvWriter.WriteField(nameof(PersonResponse.DateOfBirth));
            csvWriter.WriteField(nameof(PersonResponse.Age));
            csvWriter.WriteField(nameof(PersonResponse.Country));
            csvWriter.WriteField(nameof(PersonResponse.Address));
            csvWriter.WriteField(nameof(PersonResponse.ReceiveNewsLetter));
            csvWriter.NextRecord();

            List<PersonResponse> persons = await GetAllPersons();

            foreach (var person in persons)
            {
                csvWriter.WriteField(person.PersonName);
                csvWriter.WriteField(person.Email);
                if (person.DateOfBirth.HasValue)
                {
                    csvWriter.WriteField(person.DateOfBirth.Value.ToString("yyyy-MM-dd"));
                } else
                {
                    csvWriter.WriteField("");
                }
                    csvWriter.WriteField(person.Age);
                csvWriter.WriteField(person.Country);
                csvWriter.WriteField(person.Address);
                csvWriter.WriteField(person.ReceiveNewsLetter);
                csvWriter.NextRecord();
                csvWriter.Flush();
            }

            memoryStream.Position = 0;

            return memoryStream;
        }

        public virtual async Task<MemoryStream> GetPersonsExcel()
        {
            MemoryStream memoryStream = new MemoryStream();
            using(ExcelPackage excel = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet Worksheet = excel.Workbook.Worksheets.Add("PersonsSheet");
                Worksheet.Cells["A1"].Value = "Person Name";
                Worksheet.Cells["B1"].Value = "Email";
                Worksheet.Cells["C1"].Value = "Date Of Birth";
                Worksheet.Cells["D1"].Value = "Age";
                Worksheet.Cells["E1"].Value = "Gender";
                Worksheet.Cells["F1"].Value = "Country";
                Worksheet.Cells["G1"].Value = "Address";
                Worksheet.Cells["H1"].Value = "Receive News Letters";

                int row = 2;

                using(ExcelRange headerCells = Worksheet.Cells["A1:H1"])
                {
                    headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    headerCells.Style.Font.Bold = true;
                }
                List<PersonResponse> persons = await GetAllPersons();

                foreach (PersonResponse personResponse  in persons)
                {
                    Worksheet.Cells[row, 1].Value = personResponse.PersonName;
                    Worksheet.Cells[row, 2].Value = personResponse.Email;
                    if (personResponse.DateOfBirth.HasValue)
                    {
                        Worksheet.Cells[row, 3].Value = personResponse.DateOfBirth.Value.ToString("yyyy-MM-dd");
                    } else
                    {
                        Worksheet.Cells[row, 3].Value = "";
                    }
                    Worksheet.Cells[row, 4].Value = personResponse.Age;
                    Worksheet.Cells[row, 5].Value = personResponse.Gender;
                    Worksheet.Cells[row, 6].Value = personResponse.Country;
                    Worksheet.Cells[row, 7].Value = personResponse.Address;
                    Worksheet.Cells[row, 8].Value = personResponse.ReceiveNewsLetter;
                    row++;
                }
                Worksheet.Cells[$"A1:H{row}"].AutoFitColumns();
                await excel.SaveAsync();
            }

            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
