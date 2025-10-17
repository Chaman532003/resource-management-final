//using System;
//using System.Collections.Generic;
//using Microsoft.EntityFrameworkCore;

//namespace ResourceManagement.Data_Access_Layer.Models;

//public partial class ResourceManagementContext : DbContext
//{
//    public ResourceManagementContext()
//    {
//    }

//    public ResourceManagementContext(DbContextOptions<ResourceManagementContext> options)
//        : base(options)
//    {
//    }

//    public virtual DbSet<Alert> Alerts { get; set; }

//    public virtual DbSet<Employee> Employees { get; set; }

//    public virtual DbSet<EmployeeStatus> EmployeeStatus { get; set; }

//    public virtual DbSet<Project> Projects { get; set; }

//    public virtual DbSet<ProjectResource> ProjectResource { get; set; }

//    public virtual DbSet<ResourceManager> ResourceManager { get; set; }

//    public virtual DbSet<Report> Reports { get; set; }

//    public virtual DbSet<Role> Roles { get; set; }

//    public virtual DbSet<User> Users { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("data source=LAPTOP-FAOLKJJ4;database=ResourceManagement;integrated security=true;trustservercertificate=true;");

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<ProjectResource>()
//                 .HasKey(k => new { k.ProjId, k.ResourceManagerId });


//        modelBuilder.Entity<ProjectResource>()
//            .HasOne(s => s.Project)
//            .WithMany(p => p.ProjectResource)
//            .HasForeignKey(k => k.ProjId)
//            .OnDelete(DeleteBehavior.Cascade);

//        modelBuilder.Entity<ProjectResource>()
//            .HasOne(p => p.ResourceManager)
//            .WithMany(s => s.ProjectResource)
//            .HasForeignKey(k => k.ResourceManagerId)
//            .OnDelete(DeleteBehavior.Cascade);

//    }
//}
