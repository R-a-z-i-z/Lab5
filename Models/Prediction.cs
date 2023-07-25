using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Models
{
    public class Prediction
    {
        [Key]
        public int PredictionId { get; set; }

        [Required(ErrorMessage = "The FileName field is required.")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at most {1} characters long.", MinimumLength = 1)]
        public string FileName { get; set; }

        [Required(ErrorMessage = "The Url field is required.")]
        [Url(ErrorMessage = "The Url field must be a valid URL.")]
        public string Url { get; set; }

        [Required(ErrorMessage = "The Question field is required.")]
        public Question Question { get; set; }

        // Static property with a getter to get the list of question options
        public static IEnumerable<string> AddQuestion => Enum.GetNames(typeof(Question));
    }

    public enum Question
    {
        [Display(Name = "What will the computers look like in 20 years?")]
        Computers,

        [Display(Name = "What will the earth look like in 20 years?")]
        Earth
    }
}
