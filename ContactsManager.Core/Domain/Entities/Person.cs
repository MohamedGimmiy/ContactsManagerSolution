
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Person
    {
        [Key]
        public Guid PersonID { get; set; }
        [StringLength(40)]
        public string? PersonName    { get; set; }
        [StringLength(40)]

        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [StringLength(6)]

        public string? Gender { get; set; }
        public Guid? CountryID { get; set; }
        [StringLength(200)]

        public string? Address { get; set; }
        public bool ReceiveNewsLetter { get; set; }

        public string? TIN {  get; set; }
        [ForeignKey("CountryID")]
        public Country? Country { get; set; }

        public override string ToString()
        {
            return $"PersonID: {PersonID}, PersonName: {PersonName}, Email: {Email}, " +
                $"Date Of Birth: {DateOfBirth?.ToString("dd/MM/yyyy")}, Gender: {Gender}, " +
                $"CountryID: {CountryID}, Country: {Country?.CountryName},  Address: {Address}," +
                $"ReceiveNewsLetters: {ReceiveNewsLetter}";
        }
    }
}
