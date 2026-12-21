using Microsoft.EntityFrameworkCore;
namespace Dental.Api;
public sealed class Appointment { public int Id {get;set;} public string PatientName {get;set;}=""; public string Phone {get;set;}=""; public string? Email {get;set;} public string Service {get;set;}=""; public DateTime? PreferredDate {get;set;} public string? Message {get;set;} public string Status {get;set;}="Pending"; public DateTime CreatedAt {get;set;} }
public sealed record AppointmentInput(string PatientName,string Phone,string Service,string? Email,DateTime? PreferredDate,string? Message);
public sealed record StatusInput(string Status);
public sealed class DentalDb(DbContextOptions<DentalDb> options):DbContext(options){public DbSet<Appointment> Appointments=>Set<Appointment>(); protected override void OnModelCreating(ModelBuilder b){b.Entity<Appointment>().HasIndex(x=>x.CreatedAt);b.Entity<Appointment>().Property(x=>x.PatientName).HasMaxLength(100);b.Entity<Appointment>().Property(x=>x.Phone).HasMaxLength(30);}}