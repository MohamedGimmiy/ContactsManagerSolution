using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using RepositoryContracts;
using Serilog;
using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PersonsGetterServiceChild : PersonsGetterService
    {
        public PersonsGetterServiceChild(IPersonsRepository personsDbContext, 
            ILogger<PersonsGetterService> logger, 
            IDiagnosticContext diagnosticContext) : base(personsDbContext, logger, diagnosticContext)
        {
        }

        public async override Task<MemoryStream> GetPersonsExcel()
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
