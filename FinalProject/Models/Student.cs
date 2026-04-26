using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; } = "Maxwell Hutchins";
        public string College { get; set; } = "IT";
        public string YearInProgram { get; set; } = "3rd"; 
        public string FavoriteMajorCourse { get; set; } = "Contemporary Programing";
        public string FavoriteElectiveCourse { get; set; } = "N/A";
    }
}
