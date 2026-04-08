namespace Erohin_23_102_03.Entity
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;
    using System.Runtime.Remoting.Contexts;

    public partial class Entities : DbContext
    {
        public Entities()
            : base("name=Entities")
        {
        }

        public Entities(string connectionStringName)
            : base($"name={connectionStringName}")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }
        public virtual DbSet<Discipline> Discipline { get; set; }

        public DbSet<Discipline> Disciplines
        {
            get { return Discipline; }
            set { Discipline = value; }
        }
    }
}