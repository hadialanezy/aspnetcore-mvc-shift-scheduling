using System;
using System.ComponentModel.DataAnnotations;

namespace WorkAround.Models
{
    public enum ShiftType
    {
        Tidligvakt,
        Mellomvakt,
        Senvakt
    }

    public class Shift
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Shift has to be assigned to a ShiftType.")]
        public ShiftType Type { get; set; }

        [Required(ErrorMessage = "This field needs to be set with start-date.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "This field needs to be set with end-date.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Workspace Id is missing.")]
        public int WorkspaceId { get; set; }
        public Workspace Workspace { get; set; }

        public string EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public bool PreviouslyTaken { get; set; } = false;

        public void TakeShift(string employeeId)
        {
            EmployeeId = employeeId;
            PreviouslyTaken = false;
        }
        public void SwapShift(string employeeId)
        {
            PreviouslyTaken = true;
        }
    }
}
