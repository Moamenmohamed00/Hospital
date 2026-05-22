SET STATISTICS TIME ON;
SET STATISTICS IO ON;
SELECT *
FROM Patients
WHERE national_id = 'NID00000000525069';
SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

CREATE unique NONCLUSTERED INDEX idx_patients_national_id
ON Patients(national_id);
GO


SET STATISTICS TIME ON;
SET STATISTICS IO ON;
SELECT *
FROM Patients
WHERE national_id = 'NID00000000525069';
SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

CREATE NONCLUSTERED INDEX idx_patients_phone
ON Patients(phone_number);
GO

CREATE NONCLUSTERED INDEX idx_patients_name
ON Patients(full_name);
GO

CREATE NONCLUSTERED INDEX idx_doctors_specialization
ON Doctors(specialization);
GO

CREATE NONCLUSTERED INDEX idx_doctors_department
ON Doctors(department_id);
GO

CREATE NONCLUSTERED INDEX idx_doctors_name
ON Doctors(full_name);
GO

CREATE NONCLUSTERED INDEX idx_departments_name
ON Departments(department_name);
GO

CREATE NONCLUSTERED INDEX idx_appointments_doctor
ON Appointments(doctor_id);
GO

CREATE NONCLUSTERED INDEX idx_appointments_patient
ON Appointments(patient_id);
GO

CREATE NONCLUSTERED INDEX idx_appointments_date
ON Appointments(appointment_date);
GO

CREATE NONCLUSTERED INDEX idx_appointments_status
ON Appointments(status);
GO

CREATE NONCLUSTERED INDEX idx_medical_records_patient
ON Medical_Records(patient_id);
GO

CREATE NONCLUSTERED INDEX idx_medical_records_doctor
ON Medical_Records(doctor_id);
GO

CREATE NONCLUSTERED INDEX idx_medical_records_appointment
ON Medical_Records(appointment_id);
GO

CREATE NONCLUSTERED INDEX idx_prescriptions_record
ON Prescriptions(record_id);
GO

CREATE NONCLUSTERED INDEX idx_prescriptions_medication
ON Prescriptions(medication_name);
GO

CREATE NONCLUSTERED INDEX idx_bills_patient
ON Bills(patient_id);
GO

CREATE NONCLUSTERED INDEX idx_bills_payment_status
ON Bills(payment_status);
GO

CREATE NONCLUSTERED INDEX idx_bills_issued_date
ON Bills(issued_date);
GO

CREATE NONCLUSTERED INDEX idx_users_username
ON Users(username);
GO

CREATE NONCLUSTERED INDEX idx_users_role
ON Users(role_id);
GO

CREATE NONCLUSTERED INDEX idx_audit_table
ON Audit_Logs(table_name);
GO

CREATE NONCLUSTERED INDEX idx_audit_operation
ON Audit_Logs(operation_type);
GO

CREATE NONCLUSTERED INDEX idx_audit_date
ON Audit_Logs(changed_at);
GO
