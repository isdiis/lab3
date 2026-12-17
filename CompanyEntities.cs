using lab3.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace lab3
{
    public class CompanyEntities : DbContext
    {
        public CompanyEntities() : base("name=CompanyEntities")
        {
        }

        // Таблицы базы данных
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
    }
}