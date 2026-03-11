using ContactsApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Infrastructure
{
    public class SqlServerDbContext  : DbContext
    {
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<CustomField> CustomFields => Set<CustomField>();
        public DbSet<ContactCustomFieldValue> ContactCustomFieldValues => Set<ContactCustomFieldValue>();

        public SqlServerDbContext(DbContextOptions<SqlServerDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contact>()
                .HasIndex(x => x.Email);

            modelBuilder.Entity<Contact>()
                .HasIndex(x => x.CreatedAt);

            modelBuilder.Entity<CustomField>()
                .HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
