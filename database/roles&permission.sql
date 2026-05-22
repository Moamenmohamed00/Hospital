CREATE ROLE AdminRole;
GO

CREATE ROLE DoctorRole;
GO

CREATE ROLE ReceptionistRole;
GO

CREATE ROLE AccountantRole;
GO

GRANT SELECT, INSERT, UPDATE, DELETE
ON Patients
TO AdminRole;

GRANT SELECT, INSERT, UPDATE, DELETE
ON Doctors
TO AdminRole;

GRANT SELECT, INSERT, UPDATE, DELETE
ON Appointments
TO AdminRole;

GRANT SELECT, INSERT, UPDATE, DELETE
ON Medical_Records
TO AdminRole;

GRANT SELECT, INSERT, UPDATE, DELETE
ON Bills
TO AdminRole;

GRANT SELECT, INSERT, UPDATE, DELETE
ON Departments
TO AdminRole;

GRANT SELECT, INSERT, UPDATE, DELETE
ON Prescriptions
TO AdminRole;

GRANT SELECT
ON Audit_Logs
TO AdminRole;
GO

GRANT SELECT
ON Patients
TO DoctorRole;

GRANT SELECT
ON Appointments
TO DoctorRole;

GRANT SELECT, UPDATE
ON Medical_Records
TO DoctorRole;

GRANT SELECT
ON Prescriptions
TO DoctorRole;
GO

GRANT SELECT, INSERT, UPDATE
ON Patients
TO ReceptionistRole;

GRANT SELECT, INSERT, UPDATE
ON Appointments
TO ReceptionistRole;

GRANT SELECT
ON Doctors
TO ReceptionistRole;

GRANT SELECT
ON Departments
TO ReceptionistRole;
GO

GRANT SELECT, INSERT, UPDATE
ON Bills
TO AccountantRole;

GRANT SELECT
ON Patients
TO AccountantRole;
GO

CREATE LOGIN hospital_admin
WITH PASSWORD = 'Admin@123';
GO
CREATE USER hospital_admin
FOR LOGIN hospital_admin;
GO
ALTER ROLE AdminRole
ADD MEMBER hospital_admin;
GO

CREATE LOGIN doctor_user
WITH PASSWORD = 'Doctor@123';
GO
CREATE USER doctor_user
FOR LOGIN doctor_user;
GO
ALTER ROLE DoctorRole
ADD MEMBER doctor_user;
GO

EXECUTE AS USER = 'doctor_user';
SELECT * FROM Patients;
DELETE FROM Patients WHERE patient_id = 1;
REVERT;