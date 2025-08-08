using CRUDExample.Filters;
using CRUDExample.Filters.ActionFilters;
using CRUDExample.Filters.AuthorizationFilters;
using CRUDExample.Filters.ExceptionFilters;
using CRUDExample.Filters.ResourceFilters;
using CRUDExample.Filters.ResultFilters;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace CRUDExample.Controllers
{
    [Route("persons")]
    [TypeFilter(typeof(HandleExceptionFilter))]
    public class PersonsController : Controller
    {
        private readonly IPersonsGetterService _personsGetterService;
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly IPersonsSorterService _personsSorterService;
        private readonly IPersonsUpdaterService _personsUpdaterService;

        private readonly ICountriesService _countriesService;
        private readonly ILogger<PersonsController> _logger;
        public PersonsController(IPersonsGetterService personsGetterService,
            IPersonsAdderService personsAdderService,
            IPersonsDeleterService personsDeleterService,
            IPersonsSorterService personsSorterService,
            IPersonsUpdaterService personsUpdaterService,
            ICountriesService countriesService,
            ILogger<PersonsController> logger)
        {
            _personsGetterService = personsGetterService;
            _personsAdderService = personsAdderService;
            _personsDeleterService = personsDeleterService;
            _personsSorterService = personsSorterService;   
            _personsUpdaterService = personsUpdaterService;
            _countriesService = countriesService;
            _logger = logger;
        }

        [Route("index")]
        [Route("/")]
        [SkipFilter]
        [TypeFilter(typeof(PersonsListActionFilter))]
        //[TypeFilter(typeof(ResponseHeaderActionFilter), Arguments = new Object[] { "X-Custom-Key", "Custom-Value", 0 }, Order = 0)]
        [ResponseHeaderFilterFactory("X-Custom-Key", "Custom-Value", 0)]
        public async Task<IActionResult> Index(string searchBy,
            string? searchString, string sortBy = nameof(PersonResponse.PersonName)
            , SortedOrderOptions sortOrder = SortedOrderOptions.ASC)
        {
            _logger.LogInformation("Index action of persons controller");
            _logger.LogDebug($"searchBy: {searchBy}, searchString: {searchString}" +
                $", sortBy: {sortBy}, sortOrder: {sortOrder}");

            List<PersonResponse> persons = await _personsGetterService.GetFilteredPersons(searchBy,searchString);
            //ViewBag.CurrentSearchBy = searchBy;
            //ViewBag.CurrentSearchString = searchString;

            List<PersonResponse> sortedPersons = await _personsSorterService.GetSortedPersons(persons,sortBy,sortOrder);

            //ViewBag.CurrentSortBy = sortBy;
            //ViewBag.CurrentSortOrder = sortOrder.ToString();
            return View(sortedPersons);
        }

        [Route("create")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            List<CountryResponse> countries = await _countriesService.GetAllCountries();
            ViewBag.Countries = countries.Select(temp => 
            new SelectListItem() { Text = temp.CountryName, Value= temp.CountryID.ToString()});
            return View();
        }

        [HttpPost]
        [Route("create")]
        [TypeFilter(typeof(PersonCreateAndeEditPostActionFilter))]
        [TypeFilter(typeof(FeatureDisabledResourceFilter), Arguments = new object[] { false })]
        public async Task<IActionResult> Create(PersonAddRequest personRequest)
        {
            //if (!(ModelState.IsValid))
            //{
            //    List<CountryResponse> countries = await _countriesService.GetAllCountries();
            //    ViewBag.Countries = countries.Select(temp => new SelectListItem() { Value= temp.CountryID.ToString(), Text = temp.CountryName});
            //    ViewBag.Errors = ModelState.Values.SelectMany(v=> v.Errors).Select(e=>e.ErrorMessage).ToList();
            //    return View(personRequest);
            //}
            PersonResponse personResponse = await _personsAdderService.AddPerson(personRequest);
            return RedirectToAction("Index", "Persons");
        }

        [HttpGet]
        [Route("[action]/{personID}")]
        [TypeFilter(typeof(TokenResultFilter))]
        public async Task<IActionResult> Edit(Guid personID)
        {
            PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);

            if(personResponse == null)
            {
                return RedirectToAction("Index");
            }
            PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();

            List<CountryResponse> countries = await _countriesService.GetAllCountries();
            ViewBag.Countries = countries.Select(temp =>
            new SelectListItem() { Text = temp.CountryName, Value = temp.CountryID.ToString() });

            return View(personUpdateRequest);
        }

        [HttpPost]
        [Route(("[action]/{personID}"))]
        [TypeFilter(typeof(PersonCreateAndeEditPostActionFilter))]
        [TypeFilter(typeof(PersonsListResultFilter))]
        [TypeFilter(typeof(TokenAuthorizationFilter))]
        [TypeFilter(typeof(PersonsAlwaysRunResultFilter))]
        public async Task<IActionResult> Edit(PersonUpdateRequest personRequest)
        {
            PersonResponse? personResponse = await
                _personsGetterService.GetPersonByPersonID(personRequest.PersonID);

            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }
                PersonResponse updatePerson = await _personsUpdaterService.updatePerson(personRequest);
                return RedirectToAction("Index");

        }

        [HttpGet]
        [Route("[action]/{personID}")]
        public async Task<IActionResult> Delete(Guid? personID)
        {

            PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);

            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }
            return View(personResponse);
        }

        [HttpPost]
        [Route("[action]/{personID}")]
        public async Task<IActionResult> Delete(PersonUpdateRequest personUpdateResponse)
        {
            PersonResponse? personResponse =  await _personsGetterService.GetPersonByPersonID(personUpdateResponse.PersonID);
            if(personResponse == null)
            {
                return RedirectToAction("Index");
            }

            await _personsDeleterService.DeletePerson(personResponse.PersonID);

            return RedirectToAction("Index");
        }

        [Route("PersonsPDF")]
        public async Task<IActionResult> PersonsPDF()
        {
            List<PersonResponse> persons =  await _personsGetterService.GetAllPersons();

            return new ViewAsPdf("PersonsPDF", persons, ViewData)
            {
                PageMargins = new Margins { Top = 20, Right = 20 , Bottom = 20, Left = 20},
                PageOrientation = Orientation.Landscape
            };
        }

        [Route("PersonsCSV")]
        public async Task<IActionResult> PersonsCSV()
        {
            MemoryStream memoryStream = await _personsGetterService.GetPersonCSV();

            return File(memoryStream, "application/octet-stream", "persons.csv");
        }

        [Route("PersonsExcel")]
        public async Task<IActionResult> PersonsExcel()
        {
            MemoryStream memoryStream = await _personsGetterService.GetPersonsExcel();

            return File(memoryStream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "persons.xlsx");
        }
    }
}
