

using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace ServiceContracts
{
    public interface IPersonsUpdaterService
    {
        
        Task<PersonResponse> updatePerson(PersonUpdateRequest? personUpdateRequest);
    }
}
