

CREATE DATABASE HospitalManagementSystem;
GO

USE HospitalManagementSystem;
GO


CREATE TABLE Roles (
    role_id INT PRIMARY KEY IDENTITY(1,1),
    role_name VARCHAR(50) NOT NULL UNIQUE
);



CREATE TABLE Users (
    user_id INT PRIMARY KEY IDENTITY(1,1),
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    role_id INT NOT NULL,

    CONSTRAINT FK_Users_Roles
        FOREIGN KEY (role_id)
        REFERENCES Roles(role_id)
);



CREATE TABLE Departments (
    department_id INT PRIMARY KEY IDENTITY(1,1),
    department_name VARCHAR(100) NOT NULL UNIQUE,
    location VARCHAR(100)
);



CREATE TABLE Doctors (
    doctor_id INT PRIMARY KEY IDENTITY(1,1),
    full_name VARCHAR(100) NOT NULL,
    specialization VARCHAR(100) NOT NULL,
    phone_number VARCHAR(20) UNIQUE,
    salary DECIMAL(10,2) CHECK (salary >= 0),
    department_id INT NOT NULL,

    CONSTRAINT FK_Doctors_Departments
        FOREIGN KEY (department_id)
        REFERENCES Departments(department_id)
);



CREATE TABLE Patients (
    patient_id INT PRIMARY KEY IDENTITY(1,1),
    full_name VARCHAR(100) NOT NULL,
    date_of_birth DATE NOT NULL,
    gender VARCHAR(10)
        CHECK (gender IN ('Male', 'Female')),
    phone_number VARCHAR(20) UNIQUE,
    address VARCHAR(255),
    national_id VARCHAR(20) NOT NULL UNIQUE,
    blood_type VARCHAR(5)
);



CREATE TABLE Appointments (
    appointment_id INT PRIMARY KEY IDENTITY(1,1),

    patient_id INT NOT NULL,
    doctor_id INT NOT NULL,

    appointment_date DATETIME NOT NULL,

    status VARCHAR(20) DEFAULT 'Scheduled'
        CHECK (status IN ('Scheduled', 'Completed', 'Cancelled')),

    notes VARCHAR(255),

    CONSTRAINT FK_Appointments_Patients
        FOREIGN KEY (patient_id)
        REFERENCES Patients(patient_id),

    CONSTRAINT FK_Appointments_Doctors
        FOREIGN KEY (doctor_id)
        REFERENCES Doctors(doctor_id)
);



CREATE TABLE Medical_Records (
    record_id INT PRIMARY KEY IDENTITY(1,1),

    patient_id INT NOT NULL,
    doctor_id INT NOT NULL,
    appointment_id INT UNIQUE NOT NULL,

    diagnosis TEXT,
    treatment TEXT,
    visit_notes TEXT,

    created_at DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_MedicalRecords_Patients
        FOREIGN KEY (patient_id)
        REFERENCES Patients(patient_id),

    CONSTRAINT FK_MedicalRecords_Doctors
        FOREIGN KEY (doctor_id)
        REFERENCES Doctors(doctor_id),

    CONSTRAINT FK_MedicalRecords_Appointments
        FOREIGN KEY (appointment_id)
        REFERENCES Appointments(appointment_id)
);



CREATE TABLE Prescriptions (
    prescription_id INT PRIMARY KEY IDENTITY(1,1),

    record_id INT NOT NULL,

    medication_name VARCHAR(100) NOT NULL,
    dosage VARCHAR(100),
    instructions VARCHAR(255),

    CONSTRAINT FK_Prescriptions_MedicalRecords
        FOREIGN KEY (record_id)
        REFERENCES Medical_Records(record_id)
);



CREATE TABLE Bills (
    bill_id INT PRIMARY KEY IDENTITY(1,1),

    patient_id INT NOT NULL,

    total_amount DECIMAL(10,2)
        CHECK (total_amount >= 0),

    payment_status VARCHAR(20) DEFAULT 'Unpaid'
        CHECK (payment_status IN ('Paid', 'Unpaid', 'Partially Paid')),

    issued_date DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Bills_Patients
        FOREIGN KEY (patient_id)
        REFERENCES Patients(patient_id)
);



CREATE TABLE Audit_Logs (
    audit_id INT PRIMARY KEY IDENTITY(1,1),

    table_name VARCHAR(100) NOT NULL,
    operation_type VARCHAR(10) NOT NULL,

    old_value TEXT,
    new_value TEXT,

    performed_by VARCHAR(100),

    changed_at DATETIME DEFAULT GETDATE()
);

CREATE TRIGGER trg_AuditPatients
ON Patients
AFTER INSERT, UPDATE, DELETE
AS
BEGIN

    SET NOCOUNT ON;


    IF EXISTS (SELECT * FROM inserted)
       AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN

        INSERT INTO Audit_Logs
        (
            table_name,
            operation_type,
            old_value,
            new_value,
            performed_by,
            changed_at
        )

        SELECT
            'Patients',

            'INSERT',

            NULL,

            CONCAT(
                'patient_id=', I.patient_id,
                ', full_name=', I.full_name,
                ', national_id=', I.national_id,
                ', phone=', I.phone_number
            ),

            SYSTEM_USER,

            GETDATE()

        FROM inserted I;

    END



    ELSE IF EXISTS (SELECT * FROM deleted)
        AND NOT EXISTS (SELECT * FROM inserted)
    BEGIN

        INSERT INTO Audit_Logs
        (
            table_name,
            operation_type,
            old_value,
            new_value,
            performed_by,
            changed_at
        )

        SELECT
            'Patients',

            'DELETE',

            CONCAT(
                'patient_id=', D.patient_id,
                ', full_name=', D.full_name,
                ', national_id=', D.national_id,
                ', phone=', D.phone_number
            ),

            NULL,

            SYSTEM_USER,

            GETDATE()

        FROM deleted D;

    END



    ELSE
    BEGIN

        INSERT INTO Audit_Logs
        (
            table_name,
            operation_type,
            old_value,
            new_value,
            performed_by,
            changed_at
        )

        SELECT
            'Patients',

            'UPDATE',

            CONCAT(
                'OLD => ',
                'full_name=', D.full_name,
                ', phone=', D.phone_number,
                ', address=', D.address
            ),

            CONCAT(
                'NEW => ',
                'full_name=', I.full_name,
                ', phone=', I.phone_number,
                ', address=', I.address
            ),

            SYSTEM_USER,

            GETDATE()

        FROM inserted I
        INNER JOIN deleted D
            ON I.patient_id = D.patient_id;

    END

END;
GO