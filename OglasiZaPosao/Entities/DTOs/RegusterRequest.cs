using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class RegisterRequest
    {
        // 3–20 chars, letters/numbers/underscore
        [Required(ErrorMessage = "Naziv korisnika je obavezan")]
        [RegularExpression(@"^[A-Za-z0-9_]{3,20}$",
            ErrorMessage = "Naziv korisnika može sadržati samo slova, brojeve i '_' (3-20 karaktera).")]
        public string NazivKorisnika { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Nevažeća email adresa")]
        // Teacher requirement: regex validation
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            ErrorMessage = "Nevažeća email adresa (regex).")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password je obavezan")]
        // At least 6 chars + at least 1 letter + 1 number
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$",
            ErrorMessage = "Password mora imati najmanje 6 karaktera i sadržati bar jedno slovo i jedan broj.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda passworda je obavezna")]
        [Compare("Password", ErrorMessage = "Passwordi se ne poklapaju")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tip korisnika je obavezan")]
        public string TipKorisnika { get; set; } = string.Empty;
    }
}