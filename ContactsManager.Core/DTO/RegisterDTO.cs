using ContactsManager.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsManager.Core.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Name Can't be blank")]
        public string PersonName { get; set; } = default!;

        [Required(ErrorMessage = "Email Can't be blank")]
        [EmailAddress(ErrorMessage = "Email should be proper")]
        [Remote(action: "IsEmailAlreadyRegistered", controller: "Account",
            ErrorMessage = "Email is Already in use")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Can't be blank")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Phone should contain only numbers")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Password Can't be blank")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        [Required(ErrorMessage = "Confirm Password Can't be blank")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and confirm password must be the same")]
        public string ConfirmPassword { get; set; }= default!;

        public UserTypeOptions UserType { get; set; } = UserTypeOptions.User;
    }
}
