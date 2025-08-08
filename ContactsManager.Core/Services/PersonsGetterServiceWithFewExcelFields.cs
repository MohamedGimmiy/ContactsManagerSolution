using OfficeOpenXml;
using ServiceContracts;
using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PersonsGetterServiceWithFewExcelFields : IPersonsGetterService
    {
        private readonly PersonsGetterService _personsGetterService;

        public PersonsGetterServiceWithFewExcelFields(PersonsGetterService personsGetterService)
        {
            _personsGetterService = personsGetterService;
        }

        public async Task<List<PersonResponse>> GetAllPersons()
        {
            return await _personsGetterService.GetAllPersons();
        }

        public async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
        {
            return await _personsGetterService.GetFilteredPersons(searchBy, searchString);
        }

        public async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
        {
            return await _personsGetterService.GetPersonByPersonID(personID);
        }

        public async Task<MemoryStream> GetPersonCSV()
        {
            return await _personsGetterService.GetPersonCSV();
        }

        public async Task<MemoryStream> GetPersonsExcel()
        {
            MemoryStream memoryStream = new MemoryStream();
            using (ExcelPackage excel = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet Worksheet = excel.Workbook.Worksheets.Add("PersonsSheet");
                Worksheet.Cells["A1"].Value = "Person Name";

                Worksheet.Cells["B1"].Value = "Age";
                Worksheet.Cells["C1"].Value = "Gender";

                int row = 2;

                using (ExcelRange headerCells = Worksheet.Cells["A1:C1"])
                {
                    headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    headerCells.Style.Font.Bold = true;
                }
                List<PersonResponse> persons = await GetAllPersons();

                foreach (PersonResponse personResponse in persons)
                {
                    Worksheet.Cells[row, 1].Value = personResponse.PersonName;
                    
                    Worksheet.Cells[row, 2].Value = personResponse.Age;
                    Worksheet.Cells[row, 3].Value = personResponse.Gender;
                    row++;
                }
                Worksheet.Cells[$"A1:C{row}"].AutoFitColumns();
                await excel.SaveAsync();
            }

            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
