using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using TaskManagement.Infrastructure.Persistence;

#nullable disable

namespace TaskManagement.Infrastructure.Migrations;

[DbContext(typeof(TaskManagementDbContext))]
partial class TaskManagementDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.4")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("TaskManagement.Domain.Entities.Comment", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<string>("Content")
                .IsRequired()
                .HasMaxLength(1000)
                .HasColumnType("nvarchar(1000)");

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime2");

            b.Property<int>("TaskItemId")
                .HasColumnType("int");

            b.Property<int>("UserId")
                .HasColumnType("int");

            b.HasKey("Id");
            b.HasIndex("TaskItemId");
            b.HasIndex("UserId");
            b.ToTable("Comments");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.Project", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime2");

            b.Property<string>("Description")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            b.Property<int>("OwnerId")
                .HasColumnType("int");

            b.HasKey("Id");
            b.HasIndex("OwnerId");
            b.ToTable("Projects");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.Status", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)");

            b.HasKey("Id");
            b.ToTable("Statuses");

            b.HasData(
                new { Id = 1, Name = "To Do" },
                new { Id = 2, Name = "In Progress" },
                new { Id = 3, Name = "Done" });
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.TaskItem", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<int>("AssignedUserId")
                .HasColumnType("int");

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime2");

            b.Property<string>("Description")
                .IsRequired()
                .HasMaxLength(1000)
                .HasColumnType("nvarchar(1000)");

            b.Property<DateTime>("DueDate")
                .HasColumnType("datetime2");

            b.Property<int>("ProjectId")
                .HasColumnType("int");

            b.Property<int>("StatusId")
                .HasColumnType("int");

            b.Property<string>("Title")
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            b.HasKey("Id");
            b.HasIndex("AssignedUserId");
            b.HasIndex("ProjectId");
            b.HasIndex("StatusId");
            b.ToTable("TaskItems");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.User", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");

            b.Property<string>("PasswordHash")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<string>("Username")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.HasIndex("Username").IsUnique();
            b.ToTable("Users");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.Comment", b =>
        {
            b.HasOne("TaskManagement.Domain.Entities.TaskItem", "TaskItem")
                .WithMany("Comments")
                .HasForeignKey("TaskItemId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("TaskManagement.Domain.Entities.User", "User")
                .WithMany("Comments")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("TaskItem");
            b.Navigation("User");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.Project", b =>
        {
            b.HasOne("TaskManagement.Domain.Entities.User", "Owner")
                .WithMany("Projects")
                .HasForeignKey("OwnerId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Owner");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.TaskItem", b =>
        {
            b.HasOne("TaskManagement.Domain.Entities.User", "AssignedUser")
                .WithMany("AssignedTasks")
                .HasForeignKey("AssignedUserId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("TaskManagement.Domain.Entities.Project", "Project")
                .WithMany("TaskItems")
                .HasForeignKey("ProjectId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("TaskManagement.Domain.Entities.Status", "Status")
                .WithMany("TaskItems")
                .HasForeignKey("StatusId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("AssignedUser");
            b.Navigation("Project");
            b.Navigation("Status");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.Project", b =>
        {
            b.Navigation("TaskItems");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.Status", b =>
        {
            b.Navigation("TaskItems");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.TaskItem", b =>
        {
            b.Navigation("Comments");
        });

        modelBuilder.Entity("TaskManagement.Domain.Entities.User", b =>
        {
            b.Navigation("AssignedTasks");
            b.Navigation("Comments");
            b.Navigation("Projects");
        });
    }
}
