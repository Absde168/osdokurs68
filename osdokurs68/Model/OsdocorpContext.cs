using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace osdokurs68.Model;

public partial class OsdocorpContext : DbContext
{
    public OsdocorpContext()
    {
    }

    public OsdocorpContext(DbContextOptions<OsdocorpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Exercise> Exercises { get; set; }

    public virtual DbSet<Facility> Facilities { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<Trainer> Trainers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=osdocorp;User ID=user5;Password=user5;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PK__Client__92A7867978A907E8");

            entity.ToTable("Client", tb =>
                {
                    tb.HasTrigger("trg_Client_ЗапретОбновленияSubscriptionId");
                    tb.HasTrigger("trg_Client_ПослеВставки");
                });

            entity.Property(e => e.ContactInformation).HasMaxLength(20);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.HealthGroup).HasMaxLength(10);

            entity.HasOne(d => d.GroupNumberNavigation).WithMany(p => p.Clients)
                .HasForeignKey(d => d.GroupNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Client_Groups");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.EquipmentId).HasName("PK__Equipmen__344744796712B804");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_Equipment_ИзменениеСостояния");
                    tb.HasTrigger("trg_Equipment_ОбновитьДатуВставки");
                });

            entity.Property(e => e.EquipmentId).ValueGeneratedNever();
            entity.Property(e => e.EquipmentName).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Facility).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.FacilityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Equipment__Facil__25518C17");
        });

        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.HasKey(e => e.ExerciseName).HasName("PK__Exercise__4B95E8F6A12A32E4");

            entity.ToTable("Exercise", tb =>
                {
                    tb.HasTrigger("trg_Exercise_ЗапретИзмененияНазвания");
                    tb.HasTrigger("trg_Exercise_ПослеВставки");
                });

            entity.Property(e => e.ExerciseName).HasMaxLength(50);
            entity.Property(e => e.Duration).HasMaxLength(20);
        });

        modelBuilder.Entity<Facility>(entity =>
        {
            entity.HasKey(e => e.FacilityId).HasName("PK__Facility__5FB08A7462BEED09");

            entity.ToTable("Facility", tb =>
                {
                    tb.HasTrigger("trg_Facility_ИзменениеСтатуса");
                    tb.HasTrigger("trg_Facility_НельзяУдалятьАктивный");
                });

            entity.Property(e => e.FacilityId).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Type).HasMaxLength(30);
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.GroupNumber);

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_Groups_ОбновитьЛимит");
                    tb.HasTrigger("trg_Groups_ПослеВставки");
                });

            entity.Property(e => e.GroupNumber).ValueGeneratedNever();
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A38883C03D7");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("money");
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B498383959F");

            entity.ToTable("Schedule", tb => tb.HasTrigger("trg_Schedule_НельзяПрошлоеЗанятие"));

            entity.Property(e => e.DateTime).HasColumnType("datetime");
            entity.Property(e => e.ExerciseName).HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(50);

            entity.HasOne(d => d.ExerciseNameNavigation).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.ExerciseName)
                .HasConstraintName("FK__Schedule__Exerci__282DF8C2");

            entity.HasOne(d => d.Facility).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.FacilityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedule__Facili__2A164134");

            entity.HasOne(d => d.Trainer).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.TrainerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedule__Traine__29221CFB");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PK__Subscrip__9A2B249D51270A0D");

            entity.ToTable("Subscription", tb =>
                {
                    tb.HasTrigger("trg_Subscription_ЗапретИзмененияТипа");
                    tb.HasTrigger("trg_Subscription_ПослеВставки");
                });

            entity.Property(e => e.SubscriptionId).ValueGeneratedNever();
            entity.Property(e => e.Cost).HasColumnType("money");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.SubscriptionNavigation).WithOne(p => p.Subscription)
                .HasForeignKey<Subscription>(d => d.SubscriptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subscription_Client");
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(e => e.TrainerId).HasName("PK__Trainer__366A1A7CF764500D");

            entity.ToTable("Trainer", tb =>
                {
                    tb.HasTrigger("trg_Trainer_НельзяУдалятьЕслиЗанят");
                    tb.HasTrigger("trg_Trainer_ПослеУдаления");
                });

            entity.Property(e => e.ContactInformation).HasMaxLength(20);
            entity.Property(e => e.Experience).HasMaxLength(20);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Specialization).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
