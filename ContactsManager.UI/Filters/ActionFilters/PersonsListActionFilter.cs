using CRUDExample.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace CRUDExample.Filters.ActionFilters
{
    public class PersonsListActionFilter : IActionFilter
    {
        private readonly ILogger<PersonsListActionFilter> _logger;

        public PersonsListActionFilter(ILogger<PersonsListActionFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation("{FilterName}.{MethodName} method",
                nameof(PersonsListActionFilter),
                nameof(OnActionExecuted));
            PersonsController personscontroller   = (PersonsController)context.Controller;
            IDictionary<string, Object>? parameters = 
                (IDictionary<string, Object>?)context.HttpContext.Items["arguments"];

            if (parameters != null) {
                if (parameters.ContainsKey("searchBy"))
                {
                    personscontroller.ViewData["CurrentSearchBy"] = Convert.ToString(parameters["searchBy"]);
                }
                if (parameters.ContainsKey("searchString"))
                {
                    personscontroller.ViewData["CurrentSearchString"] = Convert.ToString(parameters["searchString"]);
                }
                if (parameters.ContainsKey("sortBy"))
                {
                    personscontroller.ViewData["CurrentSortBy"] = Convert.ToString( parameters["sortBy"]);
                } else
                {
                    personscontroller.ViewData["CurrentSortBy"] = nameof(PersonResponse.PersonName);
                }
                if (parameters.ContainsKey("sortOrder"))
                {
                    personscontroller.ViewData["CurrentSortOrder"] = Convert.ToString(parameters["sortOrder"]);
                }
                else
                {
                    personscontroller.ViewData["CurrentSortOrder"] = nameof(SortedOrderOptions.ASC);
                }
            }

            personscontroller.ViewBag.SearchFields = new Dictionary<string, string>()
            {
                {nameof(PersonResponse.PersonName), "Person Name" },
                {nameof(PersonResponse.Email), "Email" },
                {nameof(PersonResponse.DateOfBirth), "Date of Birth" },
                {nameof(PersonResponse.Gender), "Gender" },
                {nameof(PersonResponse.CountryID), "Country" },
                {nameof(PersonResponse.Address), "Address" },

            };
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation("{FilterName}.{MethodName} method",
                nameof(PersonsListActionFilter),
                nameof(OnActionExecuting));
            
            context.HttpContext.Items["arguments"] = context.ActionArguments;
            if (context.ActionArguments.ContainsKey("searhBy"))
            {
                string? searchBy = Convert.ToString(context.ActionArguments["searhBy"]);
                if (!string.IsNullOrEmpty(searchBy))
                {
                    var searchOptions = new List<string>()
                    {
                        nameof(PersonResponse.PersonName),
                        nameof(PersonResponse.Email),
                        nameof(PersonResponse.DateOfBirth),
                        nameof(PersonResponse.Gender),
                        nameof(PersonResponse.CountryID),
                        nameof(PersonResponse.Address),

                    };

                    if (searchOptions.Any(temp => temp == searchBy) == false)
                    {
                        _logger.LogInformation("SearchBy actual value is {searchBy}", searchBy);
                        context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
                        _logger.LogInformation("SearchBy updated value is {searchBy}", context.ActionArguments["searhBy"]);


                    }

                }
            }
        }
    }
}
