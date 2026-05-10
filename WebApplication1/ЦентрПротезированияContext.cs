using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1;

public partial class ЦентрПротезированияContext : DbContext
{
    public ЦентрПротезированияContext()
    {
    }

    public ЦентрПротезированияContext(DbContextOptions<ЦентрПротезированияContext> options)
        : base(options)
    {
    }

    public virtual DbSet<БионическийПротез> БионическийПротез { get; set; }

    public virtual DbSet<ГарантийныйТалон> ГарантийныйТалон { get; set; }

    public virtual DbSet<Пациент> Пациент { get; set; }

    public virtual DbSet<СервисноеОбслуживание> СервисноеОбслуживание { get; set; }

    public virtual DbSet<Сотрудник> Сотрудникs { get; set; }

    public virtual DbSet<УстановкаПротеза> УстановкаПротеза { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Центр протезирования;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<БионическийПротез>(entity =>
        {
            entity.HasKey(e => e.КодПротеза).IsClustered(false);

            entity.ToTable("Бионический_протез");

            entity.HasIndex(e => e.КодПротеза, "XPKБионический_протез")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.КодПротеза)
                .ValueGeneratedNever()
                .HasColumnName("Код_протеза");
            entity.Property(e => e.Модель).HasMaxLength(50);
            entity.Property(e => e.НаличиеМиоДатчиков)
                .HasMaxLength(3)
                .HasColumnName("Наличие_мио_датчиков");
            entity.Property(e => e.Производитель).HasMaxLength(50);
            entity.Property(e => e.СрокСлужбы)
                .HasMaxLength(20)
                .HasColumnName("Срок_службы");
            entity.Property(e => e.Стоимость).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ТипКонечности)
                .HasMaxLength(20)
                .HasColumnName("Тип_конечности");
        });

        modelBuilder.Entity<ГарантийныйТалон>(entity =>
        {
            entity.HasKey(e => e.НомерТалона).IsClustered(false);

            entity.ToTable("Гарантийный_талон");

            entity.HasIndex(e => new { e.НомерТалона, e.КодПротеза, e.КодПациента }, "XPKГарантийный_талон")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.НомерТалона).ValueGeneratedOnAdd().HasColumnName("Номер_талона");
            entity.Property(e => e.КодУстановки).HasColumnName("Код_установки");
            entity.Property(e => e.КодПациента).HasColumnName("Код_пациента");
            entity.Property(e => e.КодПротеза).HasColumnName("Код_протеза");
            entity.Property(e => e.СрокГарантии)
                .HasMaxLength(50)
                .HasColumnName("Срок_гарантии");
            entity.Property(e => e.УсловияГарантии)
                .HasMaxLength(200)
                .HasColumnName("Условия_гарантии");

            entity.HasOne(d => d.КодПациентаNavigation).WithMany(p => p.ГарантийныйТалонs)
                .HasForeignKey(d => d.КодПациента)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Гарантия_Пациент");

            entity.HasOne(d => d.КодПротезаNavigation).WithMany(p => p.ГарантийныйТалонs)
                .HasForeignKey(d => d.КодПротеза)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Гарантия_Протез");
        });

        modelBuilder.Entity<Пациент>(entity =>
        {
            entity.HasKey(e => e.КодПациента).IsClustered(false);

            entity.ToTable("Пациент");

            entity.HasIndex(e => e.КодПациента, "XPKПациент")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.КодПациента).ValueGeneratedOnAdd().HasColumnName("Код_пациента");
            entity.Property(e => e.Адрес).HasMaxLength(150);
            entity.Property(e => e.ДатаРождения).HasColumnName("Дата_рождения");
            entity.Property(e => e.КонтактныеДанные)
                .HasMaxLength(100)
                .HasColumnName("Контактные_данные");
            entity.Property(e => e.МедицинскийДиагноз)
                .HasMaxLength(200)
                .HasColumnName("Медицинский_диагноз");
            entity.Property(e => e.Фио)
                .HasMaxLength(100)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<СервисноеОбслуживание>(entity =>
        {
            entity.HasKey(e => e.КодОбслуживания).IsClustered(false);

            entity.ToTable("Сервисное_обслуживание");

            entity.HasIndex(e => e.КодОбслуживания, "XPKСервисное_обслуживание")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.КодОбслуживания)
                .ValueGeneratedNever()
                .HasColumnName("Код_обслуживания");
            entity.Property(e => e.ВидРабот)
                .HasMaxLength(100)
                .HasColumnName("Вид_работ");
            entity.Property(e => e.ДатаОбращения).HasColumnName("Дата_обращения");
            entity.Property(e => e.КодПротеза).HasColumnName("Код_протеза");
            entity.Property(e => e.Результат).HasMaxLength(200);
            entity.Property(e => e.СтоимостьРабот)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Стоимость_работ");

            entity.HasOne(d => d.КодПротезаNavigation).WithMany(p => p.СервисноеОбслуживаниеs)
                .HasForeignKey(d => d.КодПротеза)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Сервис_Протез");
        });

        modelBuilder.Entity<Сотрудник>(entity =>
        {
            entity.HasKey(e => e.КодСотрудника).IsClustered(false);

            entity.ToTable("Сотрудник");

            entity.HasIndex(e => e.КодСотрудника, "XPKСотрудник")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.КодСотрудника)
                .ValueGeneratedNever()
                .HasColumnName("Код_сотрудника");
            entity.Property(e => e.Должность).HasMaxLength(50);
            entity.Property(e => e.Телефон).HasMaxLength(30);
            entity.Property(e => e.Фио)
                .HasMaxLength(100)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<УстановкаПротеза>(entity =>
        {
            entity.HasKey(e => e.КодУстановки).IsClustered(false);

            entity.ToTable("Установка_протеза");

            entity.HasIndex(e => e.КодУстановки, "XPKУстановка_протеза")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.КодУстановки)
                .ValueGeneratedOnAdd()
                .HasColumnName("Код_установки");
            entity.Property(e => e.ВрачОтветственный)
                .HasMaxLength(100)
                .HasColumnName("Врач_ответственный");
            entity.Property(e => e.ДатаУстановки).HasColumnName("Дата_установки");
            entity.Property(e => e.КодПациента).HasColumnName("Код_пациента");
            entity.Property(e => e.КодПротеза).HasColumnName("Код_протеза");
            entity.Property(e => e.Статус).HasMaxLength(30);

            entity.HasOne(d => d.КодПациентаNavigation).WithMany(p => p.УстановкаПротезаs)
                .HasForeignKey(d => d.КодПациента)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Установка_Пациент");

            entity.HasOne(d => d.КодПротезаNavigation).WithMany(p => p.УстановкаПротезаs)
                .HasForeignKey(d => d.КодПротеза)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Установка_Протез");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
