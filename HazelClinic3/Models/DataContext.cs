using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using HazelClinic3.Controllers;
using HazelClinic3.Models;

namespace HazelClinic3.Models
{
    public class DataContext : DbContext
    {

        public DataContext() : base("con") {}
        public DbSet<User1> Users2 { get; set; }

        public System.Data.Entity.DbSet<HazelClinic3.Models.User1> GetUsers() { return Users2; }
        
    }
}