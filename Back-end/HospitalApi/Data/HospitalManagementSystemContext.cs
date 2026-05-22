using System;
using System.Collections.Generic;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Data;

public partial class HospitalManagementSystemContext : DbContext
{
    public HospitalManagementSystemContext()
    {
    }

    public HospitalManagementSystemContext(DbContextOptions<HospitalManagementSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Bill> Bills { get; set; }

    public virtual DbSet<CompletedAppointmentsView> CompletedAppointmentsViews { get; set; }

    public virtual DbSet<DailyAppointmentsSummary> DailyAppointmentsSummaries { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DepartmentDoctorsView> DepartmentDoctorsViews { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorScheduleView> DoctorScheduleViews { get; set; }

    public virtual DbSet<MedicalRecord> MedicalRecords { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PatientMedicalHistoryView> PatientMedicalHistoryViews { get; set; }

    public virtual DbSet<Prescription> Prescriptions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<UnpaidBillsView> UnpaidBillsViews { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__A50828FC0930C1FD");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_AuditAppointments");
                    tb.HasTrigger("trg_PreventOverlappingAppointments");
                });

            entity.HasIndex(e => e.AppointmentDate, "idx_appointments_date");

            entity.HasIndex(e => e.DoctorId, "idx_appointments_doctor");

            entity.HasIndex(e => e.PatientId, "idx_appointments_patient");

            entity.HasIndex(e => e.Status, "idx_appointments_status");

            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.AppointmentDate)
                .HasColumnType("datetime")
                .HasColumnName("appointment_date");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_id");
            entity.Property(e => e.Notes)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("notes");
            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Scheduled")
                .HasColumnName("status");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Doctors");

            entity.HasOne(d => d.Patient).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Patients");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__Audit_Lo__5AF33E33C240D7E1");

            entity.ToTable("Audit_Logs");

            entity.HasIndex(e => e.ChangedAt, "idx_audit_date");

            entity.HasIndex(e => e.OperationType, "idx_audit_operation");

            entity.HasIndex(e => e.TableName, "idx_audit_table");

            entity.Property(e => e.AuditId).HasColumnName("audit_id");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("changed_at");
            entity.Property(e => e.NewValue)
                .HasColumnType("text")
                .HasColumnName("new_value");
            entity.Property(e => e.OldValue)
                .HasColumnType("text")
                .HasColumnName("old_value");
            entity.Property(e => e.OperationType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("operation_type");
            entity.Property(e => e.PerformedBy)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("performed_by");
            entity.Property(e => e.TableName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("table_name");
        });

        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.BillId).HasName("PK__Bills__D706DDB3DAD77F1B");

            entity.HasIndex(e => e.IssuedDate, "idx_bills_issued_date");

            entity.HasIndex(e => e.PatientId, "idx_bills_patient");

            entity.HasIndex(e => e.PaymentStatus, "idx_bills_payment_status");

            entity.Property(e => e.BillId).HasColumnName("bill_id");
            entity.Property(e => e.IssuedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("issued_date");
            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Unpaid")
                .HasColumnName("payment_status");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_amount");

            entity.HasOne(d => d.Patient).WithMany(p => p.Bills)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bills_Patients");
        });

        modelBuilder.Entity<CompletedAppointmentsView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CompletedAppointmentsView");

            entity.Property(e => e.AppointmentDate)
                .HasColumnType("datetime")
                .HasColumnName("appointment_date");
            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.DoctorName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("doctor_name");
            entity.Property(e => e.Notes)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("notes");
            entity.Property(e => e.PatientName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("patient_name");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<DailyAppointmentsSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DailyAppointmentsSummary");

            entity.Property(e => e.AppointmentDay).HasColumnName("appointment_day");
            entity.Property(e => e.CancelledAppointments).HasColumnName("cancelled_appointments");
            entity.Property(e => e.CompletedAppointments).HasColumnName("completed_appointments");
            entity.Property(e => e.TotalAppointments).HasColumnName("total_appointments");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__C2232422189BE980");

            entity.ToTable(tb => tb.HasTrigger("trg_AuditDepartments"));

            entity.HasIndex(e => e.DepartmentName, "UQ__Departme__226ED15773286301").IsUnique();

            entity.HasIndex(e => e.DepartmentName, "idx_departments_name");

            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("department_name");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("location");
        });

        modelBuilder.Entity<DepartmentDoctorsView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DepartmentDoctorsView");

            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("department_name");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("full_name");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("location");
            entity.Property(e => e.Salary)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salary");
            entity.Property(e => e.Specialization)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("specialization");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.DoctorId).HasName("PK__Doctors__F3993564578D1286");

            entity.ToTable(tb => tb.HasTrigger("trg_AuditDoctors"));

            entity.HasIndex(e => e.PhoneNumber, "UQ__Doctors__A1936A6BD7788DBF").IsUnique();

            entity.HasIndex(e => e.DepartmentId, "idx_doctors_department");

            entity.HasIndex(e => e.FullName, "idx_doctors_name");

            entity.HasIndex(e => e.Specialization, "idx_doctors_specialization");

            entity.Property(e => e.DoctorId).HasColumnName("doctor_id");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("full_name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone_number");
            entity.Property(e => e.Salary)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salary");
            entity.Property(e => e.Specialization)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("specialization");

            entity.HasOne(d => d.Department).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doctors_Departments");
        });

        modelBuilder.Entity<DoctorScheduleView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DoctorScheduleView");

            entity.Property(e => e.AppointmentDate)
                .HasColumnType("datetime")
                .HasColumnName("appointment_date");
            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_id");
            entity.Property(e => e.DoctorName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("doctor_name");
            entity.Property(e => e.Notes)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("notes");
            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.PatientName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("patient_name");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<MedicalRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Medical___BFCFB4DDBCED5109");

            entity.ToTable("Medical_Records");

            entity.HasIndex(e => e.AppointmentId, "UQ__Medical___A50828FD7A2C4ECA").IsUnique();

            entity.HasIndex(e => e.AppointmentId, "idx_medical_records_appointment");

            entity.HasIndex(e => e.DoctorId, "idx_medical_records_doctor");

            entity.HasIndex(e => e.PatientId, "idx_medical_records_patient");

            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Diagnosis)
                .HasColumnType("text")
                .HasColumnName("diagnosis");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_id");
            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.Treatment)
                .HasColumnType("text")
                .HasColumnName("treatment");
            entity.Property(e => e.VisitNotes)
                .HasColumnType("text")
                .HasColumnName("visit_notes");

            entity.HasOne(d => d.Appointment).WithOne(p => p.MedicalRecord)
                .HasForeignKey<MedicalRecord>(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MedicalRecords_Appointments");

            entity.HasOne(d => d.Doctor).WithMany(p => p.MedicalRecords)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MedicalRecords_Doctors");

            entity.HasOne(d => d.Patient).WithMany(p => p.MedicalRecords)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MedicalRecords_Patients");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK__Patients__4D5CE47650BBF852");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_AuditPatients");
                    tb.HasTrigger("trg_PreventPatientDeletion");
                });

            entity.HasIndex(e => e.NationalId, "UQ__Patients__9560E95DBB504E55").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "UQ__Patients__A1936A6B6FA5CF2F").IsUnique();

            entity.HasIndex(e => e.FullName, "idx_patients_name");

            entity.HasIndex(e => e.NationalId, "idx_patients_national_id").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "idx_patients_phone");

            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.BloodType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("blood_type");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("full_name");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("gender");
            entity.Property(e => e.NationalId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("national_id");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone_number");
        });

        modelBuilder.Entity<PatientMedicalHistoryView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PatientMedicalHistoryView");

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Diagnosis)
                .HasColumnType("text")
                .HasColumnName("diagnosis");
            entity.Property(e => e.DoctorName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("doctor_name");
            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.PatientName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("patient_name");
            entity.Property(e => e.Treatment)
                .HasColumnType("text")
                .HasColumnName("treatment");
            entity.Property(e => e.VisitNotes)
                .HasColumnType("text")
                .HasColumnName("visit_notes");
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasKey(e => e.PrescriptionId).HasName("PK__Prescrip__3EE444F8E8D22D84");

            entity.HasIndex(e => e.MedicationName, "idx_prescriptions_medication");

            entity.HasIndex(e => e.RecordId, "idx_prescriptions_record");

            entity.Property(e => e.PrescriptionId).HasColumnName("prescription_id");
            entity.Property(e => e.Dosage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("dosage");
            entity.Property(e => e.Instructions)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("instructions");
            entity.Property(e => e.MedicationName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("medication_name");
            entity.Property(e => e.RecordId).HasColumnName("record_id");

            entity.HasOne(d => d.Record).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.RecordId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescriptions_MedicalRecords");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__760965CCB9B9E87F");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__783254B18C7BCD47").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<UnpaidBillsView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("UnpaidBillsView");

            entity.Property(e => e.BillId).HasColumnName("bill_id");
            entity.Property(e => e.IssuedDate)
                .HasColumnType("datetime")
                .HasColumnName("issued_date");
            entity.Property(e => e.PatientId).HasColumnName("patient_id");
            entity.Property(e => e.PatientName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("patient_name");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("payment_status");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_amount");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370FD9A1DA53");

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC572AEC937B5").IsUnique();

            entity.HasIndex(e => e.RoleId, "idx_users_role");

            entity.HasIndex(e => e.Username, "idx_users_username");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("full_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password_hash");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("username");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
