using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Percobaan_CRUD.Models
{
    public class Budget
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal TotalBudget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsRepeat { get; set; }
        public string Status { get; set; }
    }

}
