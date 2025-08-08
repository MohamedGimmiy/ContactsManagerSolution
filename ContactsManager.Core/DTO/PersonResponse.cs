
using Entities;
using ServiceContracts.Enums;

namespace ServiceContracts.DTO
{
    public class PersonResponse
    {
        public Guid PersonID { get; set; }
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public Guid? CountryID { get; set; }
        public string? Address { get; set; }
        public double? Age { get; set; }
        public bool ReceiveNewsLetter { get; set; }
        public string? Country { get; set; }


        public override bool Equals(object? obj)
        {
            if (obj == null) return false;

            if (obj.GetType() != typeof(PersonResponse)) return false;

            PersonResponse person = (PersonResponse)obj;
            return PersonID == person.PersonID && PersonName == person.PersonName
                && Email == person.Email && Address == person.Address
                && ReceiveNewsLetter == person.ReceiveNewsLetter
                && Gender == person.Gender && CountryID == person.CountryID
                && DateOfBirth == person.DateOfBirth;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return $"Person ID:{PersonID}, Person Name: {PersonName}, " +
                $"Email: {Email}, Date of Birth: {DateOfBirth?.ToString("d")}, " +
                $"Country: {Country}, CountryID: {CountryID}, Address: {Address}," +
                $" Recieve News Letter: {ReceiveNewsLetter}";
        }
        public PersonUpdateRequest ToPersonUpdateRequest()
        {
            return new PersonUpdateRequest()
            {
                PersonID = PersonID,
                PersonName = PersonName,
                Email = Email,
                Address = Address,
                CountryID = CountryID,
                DateOfBirth = DateOfBirth,
                Gender = (GenderOptions) Enum.Parse(typeof(GenderOptions), Gender,true) ,
                ReceiveNewsLetter = ReceiveNewsLetter
            };
        }
    }

    public static class PersonExtensions {
        public static PersonResponse ToPersonResponse(this Person person)
        {
            return new PersonResponse()
            {
                Address = person.Address,
                CountryID = person.CountryID,
                DateOfBirth = person.DateOfBirth,
                Email = person.Email,
                PersonName = person.PersonName,
                PersonID = person.PersonID,
                ReceiveNewsLetter = person.ReceiveNewsLetter,
                Gender = person.Gender,
                Age = (person.DateOfBirth != null)? Math.Round((DateTime.Now - person.DateOfBirth.Value).TotalDays/365.25) : null,
                Country = person.Country?.CountryName
            };
        }


    }
}
