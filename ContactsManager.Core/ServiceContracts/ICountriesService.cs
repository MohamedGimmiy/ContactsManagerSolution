using Microsoft.AspNetCore.Http;
using ServiceContracts.DTO;
namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic 
    /// </summary>
    public interface ICountriesService
    {
        /// <summary>
        /// Adds a country object to a list of countries
        /// </summary> 
        /// <param name="request">Country object to be added</param>
        /// <returns>returns country object with new id</returns>
        Task< CountryResponse> AddCountry(CountryAddRequest? request);

        /// <summary>
        /// Returns all countris from the list
        /// </summary>
        /// <returns>Returns all countris from the list as List<CountryRespose></returns>
        Task<List<CountryResponse>> GetAllCountries();

        /// <summary>
        /// returns a country obj based on the given country id
        /// </summary>
        /// <param name="countryID"> CountryID (guid) to search</param>
        /// <returns>Matching country obj as country response object</returns>
        Task<CountryResponse?> GetCountryByCountryID(Guid? countryID);

        Task<int> UploadCountriesFromExcelFile(IFormFile formFile);
    }
}
