using System.Data.Entity;
using WpfAppl.Model;

namespace WpfAppl
{
    public class CompanyEntities : DbContext
    {
        public CompanyEntities() : base("name=CompanyEntities")
        {
        }

        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
    }
}
