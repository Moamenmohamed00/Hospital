USE HospitalManagementSystem;
GO

-- These indexes are for the API view endpoints when the tables contain large data.
-- They match the new paged/filtered access patterns in ViewsController.

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'idx_appointments_status_date_cover'
      AND object_id = OBJECT_ID('dbo.Appointments')
)
BEGIN
    CREATE NONCLUSTERED INDEX idx_appointments_status_date_cover
    ON dbo.Appointments(status, appointment_date DESC)
    INCLUDE (appointment_id, patient_id, doctor_id, notes);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'idx_appointments_doctor_date_cover'
      AND object_id = OBJECT_ID('dbo.Appointments')
)
BEGIN
    CREATE NONCLUSTERED INDEX idx_appointments_doctor_date_cover
    ON dbo.Appointments(doctor_id, appointment_date DESC)
    INCLUDE (appointment_id, patient_id, status, notes);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'idx_appointments_date_status_cover'
      AND object_id = OBJECT_ID('dbo.Appointments')
)
BEGIN
    CREATE NONCLUSTERED INDEX idx_appointments_date_status_cover
    ON dbo.Appointments(appointment_date DESC, status)
    INCLUDE (appointment_id, patient_id, doctor_id, notes);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'idx_bills_status_date_cover'
      AND object_id = OBJECT_ID('dbo.Bills')
)
BEGIN
    CREATE NONCLUSTERED INDEX idx_bills_status_date_cover
    ON dbo.Bills(payment_status, issued_date DESC)
    INCLUDE (bill_id, patient_id, total_amount);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'idx_medical_records_patient_date_cover'
      AND object_id = OBJECT_ID('dbo.Medical_Records')
)
BEGIN
    CREATE NONCLUSTERED INDEX idx_medical_records_patient_date_cover
    ON dbo.Medical_Records(patient_id, created_at DESC)
    INCLUDE (doctor_id, appointment_id);
END
GO
