INSERT INTO Departments (department_name, location)
VALUES
('Cardiology', 'Floor 1'),
('Neurology', 'Floor 2'),
('Orthopedics', 'Floor 3'),
('Pediatrics', 'Floor 4'),
('Dermatology', 'Floor 5'),
('Oncology', 'Floor 6'),
('Radiology', 'Floor 7'),
('Emergency', 'Ground Floor');

INSERT INTO Roles (role_name)
VALUES
('Admin'),
('Doctor'),
('Receptionist'),
('Accountant');

INSERT INTO Users (
    username,
    password_hash,
    full_name,
    role_id
)
VALUES
('admin1', 'hashed_pass', 'Ahmed Hassan', 1),
('doctor1', 'hashed_pass', 'Mohamed Ali', 2),
('reception1', 'hashed_pass', 'Sara Adel', 3),
('account1', 'hashed_pass', 'Mona Samy', 4);

WITH Numbers AS (
    SELECT TOP 1000
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS num
    FROM sys.objects
)
INSERT INTO Doctors (
    full_name,
    specialization,
    phone_number,
    salary,
    department_id
)
SELECT
    'Doctor_' + CAST(num AS VARCHAR),

    CASE num % 5
        WHEN 0 THEN 'Cardiologist'
        WHEN 1 THEN 'Neurologist'
        WHEN 2 THEN 'Orthopedic'
        WHEN 3 THEN 'Pediatrician'
        ELSE 'Dermatologist'
    END,

    '011' + RIGHT('00000000' + CAST(num AS VARCHAR), 8),

    10000 + (num * 10),

    (num % 8) + 1

FROM Numbers;

SET NOCOUNT ON;
WITH Numbers AS (
    SELECT TOP 1000000
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS num
    FROM sys.objects a
    CROSS JOIN sys.objects b
    CROSS JOIN sys.objects c
)
INSERT INTO Patients (
    full_name,
    date_of_birth,
    gender,
    phone_number,
    address,
    national_id,
    blood_type
)
SELECT
    'Patient_' + CAST(num AS VARCHAR),
    
    DATEADD(DAY, -(num % 20000), GETDATE()),
    
    CASE
        WHEN num % 2 = 0 THEN 'Male'
        ELSE 'Female'
    END,

    '010' + RIGHT('00000000' + CAST(num AS VARCHAR), 8),

    'Cairo Address ' + CAST(num AS VARCHAR),

    'NID' + RIGHT('00000000000000' + CAST(num AS VARCHAR), 14),

    CASE num % 8
        WHEN 0 THEN 'A+'
        WHEN 1 THEN 'A-'
        WHEN 2 THEN 'B+'
        WHEN 3 THEN 'B-'
        WHEN 4 THEN 'AB+'
        WHEN 5 THEN 'AB-'
        WHEN 6 THEN 'O+'
        ELSE 'O-'
    END
FROM Numbers;

WITH Numbers AS (
    SELECT TOP 2000000
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS num
    FROM sys.objects a
    CROSS JOIN sys.objects b
    CROSS JOIN sys.objects c
),

DoctorList AS (
    SELECT
        doctor_id,
        ROW_NUMBER() OVER (ORDER BY doctor_id) AS rn
    FROM Doctors
),

PatientList AS (
    SELECT
        patient_id,
        ROW_NUMBER() OVER (ORDER BY patient_id) AS rn
    FROM Patients
)

INSERT INTO Appointments (
    patient_id,
    doctor_id,
    appointment_date,
    status,
    notes
)

SELECT
    P.patient_id,
    D.doctor_id,

    DATEADD(MINUTE, N.num, '2025-01-01'),

    CASE N.num % 3
        WHEN 0 THEN 'Scheduled'
        WHEN 1 THEN 'Completed'
        ELSE 'Cancelled'
    END,

    'Appointment Notes ' + CAST(N.num AS VARCHAR)

FROM Numbers N

JOIN PatientList P
    ON P.rn = ((N.num - 1) % 1000000) + 1

JOIN DoctorList D
    ON D.rn = ((N.num - 1) % (SELECT COUNT(*) FROM Doctors)) + 1;

INSERT INTO Medical_Records (
    patient_id,
    doctor_id,
    appointment_id,
    diagnosis,
    treatment,
    visit_notes
)
SELECT TOP 500000
    patient_id,
    doctor_id,
    appointment_id,
    'Diagnosis Example',
    'Treatment Example',
    'Visit Notes Example'

FROM Appointments
WHERE status = 'Completed';

INSERT INTO Prescriptions (
    record_id,
    medication_name,
    dosage,
    instructions
)
SELECT TOP 500000
    record_id,
    'Paracetamol',
    '500mg',
    'Twice daily'

FROM Medical_Records;

INSERT INTO Bills (
    patient_id,
    total_amount,
    payment_status
)
SELECT TOP 1000000
    patient_id,

    (ABS(CHECKSUM(NEWID())) % 5000) + 500,

    CASE patient_id % 3
        WHEN 0 THEN 'Paid'
        WHEN 1 THEN 'Unpaid'
        ELSE 'Partially Paid'
    END

FROM Patients;