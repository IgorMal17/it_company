using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace it_company.models;

public partial class ItCompanyContext : DbContext
{
    public ItCompanyContext()
    {
    }

    public ItCompanyContext(DbContextOptions<ItCompanyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectsUser> ProjectsUsers { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolesInTheProject> RolesInTheProjects { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=it_company;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("priorities_pkey");

            entity.ToTable("priorities");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Priority1).HasColumnName("priority");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.FkStatus).HasColumnName("fk_status");
            entity.Property(e => e.FkUser).HasColumnName("fk_user");
            entity.Property(e => e.ProjectName).HasColumnName("project_name");
            entity.Property(e => e.StartDate).HasColumnName("start_date");

            entity.HasOne(d => d.FkStatusNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.FkStatus)
                .HasConstraintName("projects_fk_status_fkey");

            entity.HasOne(d => d.FkUserNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.FkUser)
                .HasConstraintName("projects_fk_user_fkey");
        });

        modelBuilder.Entity<ProjectsUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_users_pkey");

            entity.ToTable("projects_users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FkProject).HasColumnName("fk_project");
            entity.Property(e => e.FkRole).HasColumnName("fk_role");
            entity.Property(e => e.FkUser).HasColumnName("fk_user");

            entity.HasOne(d => d.FkProjectNavigation).WithMany(p => p.ProjectsUsers)
                .HasForeignKey(d => d.FkProject)
                .HasConstraintName("projects_users_fk_project_fkey");

            entity.HasOne(d => d.FkRoleNavigation).WithMany(p => p.ProjectsUsers)
                .HasForeignKey(d => d.FkRole)
                .HasConstraintName("projects_users_fk_role_fkey");

            entity.HasOne(d => d.FkUserNavigation).WithMany(p => p.ProjectsUsers)
                .HasForeignKey(d => d.FkUser)
                .HasConstraintName("projects_users_fk_user_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Role1).HasColumnName("role");
        });

        modelBuilder.Entity<RolesInTheProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_in_the_project_pkey");

            entity.ToTable("roles_in_the_project");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleInProject).HasColumnName("role_ in_project");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_pkey");

            entity.ToTable("statuses");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Status1).HasColumnName("status");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tasks_pkey");

            entity.ToTable("tasks");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreationDate).HasColumnName("creation_date");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.FkPriority).HasColumnName("fk_priority");
            entity.Property(e => e.FkProject).HasColumnName("fk_project");
            entity.Property(e => e.FkStatus).HasColumnName("fk_status");
            entity.Property(e => e.FkUser).HasColumnName("fk_user");
            entity.Property(e => e.Task1).HasColumnName("task");

            entity.HasOne(d => d.FkPriorityNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.FkPriority)
                .HasConstraintName("tasks_fk_priority_fkey");

            entity.HasOne(d => d.FkProjectNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.FkProject)
                .HasConstraintName("tasks_fk_project_fkey");

            entity.HasOne(d => d.FkStatusNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.FkStatus)
                .HasConstraintName("tasks_fk_status_fkey");

            entity.HasOne(d => d.FkUserNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.FkUser)
                .HasConstraintName("tasks_fk_user_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('user_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FkRole).HasColumnName("fk_role");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.Password).HasColumnName("password");

            entity.HasOne(d => d.FkRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.FkRole)
                .HasConstraintName("users_fk_role_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
