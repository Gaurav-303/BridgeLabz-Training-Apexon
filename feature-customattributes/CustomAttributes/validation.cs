using logicalproblems.custom_exception;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace logicalproblems.feature2.CustomAttributes
{
    internal class validation
    {
        [Required]
        public string name { get; set; }
        [Range(18,24)]
        public int Age { get; set; }
        [EmailAddress]
        public string  Email{get; set;}
    }
    public class main
    {
        public static void Main(string[] args)
        {
            validation valid = new validation
            {
                name = "",
                Age = 15,
                Email = "wrong email format"


            };
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(valid);
            bool isValid = Validator.TryValidateObject(valid, validationContext, validationResults, true);
            if (isValid)
            {
                Console.WriteLine("user model is valid ");
            }
            else
            {
                Console.WriteLine("validation error");
                foreach(var  error in validationResults)
                {
                    Console.WriteLine("-" + error.ErrorMessage);

                }
                    
               
            }



        }
    }
}
