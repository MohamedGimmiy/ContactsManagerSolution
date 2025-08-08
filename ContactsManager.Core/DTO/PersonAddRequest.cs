

using Entities;
using ServiceContracts.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class PersonAddRequest
    {
        [Required(ErrorMessage = "Person Name can not be blank")]
        public string? PersonName { get; set; }
        [Required(ErrorMessage ="Email can not be blank")]
        [EmailAddress(ErrorMessage ="Email Address should be a valid email")]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage ="Please select a gender of the person")]
        public GenderOptions? Gender { get; set; }
        [Required(ErrorMessage ="Please select a country")]
        public Guid? CountryID { get; set; }
        public string? Address { get; set; }
        public bool ReceiveNewsLetter { get; set; }


        public Person ToPerson()
        {
            return new Person()
            {
                PersonName = PersonName,
                Email = Email,
                DateOfBirth = DateOfBirth,
                Address = Address,
                ReceiveNewsLetter = ReceiveNewsLetter,
                Gender = Gender.ToString(),
                CountryID = CountryID,
            };
        }
    }
}
