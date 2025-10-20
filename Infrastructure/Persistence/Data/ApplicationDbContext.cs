using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }


    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<BusCategory> BusCategories => Set<BusCategory>();
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<CategoryImage> CategoryImages => Set<CategoryImage>();
    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<EndBranch> EndBranches => Set<EndBranch>();
    public DbSet<PublicActivity> PublicActivities => Set<PublicActivity>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<StartBranch> StartBranches => Set<StartBranch>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Trip> Trips => Set<Trip>();
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
