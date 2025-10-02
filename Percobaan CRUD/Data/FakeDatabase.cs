using Microsoft.AspNetCore.Mvc;
using Percobaan_CRUD.Models;

namespace Percobaan_CRUD.Data
{
    public static class FakeDatabase
    {
        public static List<Category> Categories = new List<Category>();
        public static List<Budget> Budgets = new List<Budget>();
    }
}
