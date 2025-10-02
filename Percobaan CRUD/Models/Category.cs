using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Percobaan_CRUD.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Type { get; set; } // income / expense
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // active / not active
    }
}
