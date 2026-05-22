CREATE VIEW DoctorScheduleView
AS
SELECT
    A.appointment_id,

    D.doctor_id,
    D.full_name AS doctor_name,

    P.patient_id,
    P.full_name AS patient_name,

    A.appointment_date,
    A.status,
    A.notes

FROM Appointments A

INNER JOIN Doctors D
    ON A.doctor_id = D.doctor_id

INNER JOIN Patients P
    ON A.patient_id = P.patient_id;
GO
SELECT TOP 100 *
FROM DoctorScheduleView;

CREATE VIEW UnpaidBillsView
AS

SELECT
    B.bill_id,

    P.patient_id,
    P.full_name AS patient_name,

    B.total_amount,
    B.payment_status,
    B.issued_date

FROM Bills B

INNER JOIN Patients P
    ON B.patient_id = P.patient_id

WHERE B.payment_status <> 'Paid';
GO
SELECT TOP 100 *
FROM UnpaidBillsView;

CREATE or alter VIEW CompletedAppointmentsView
AS

SELECT
    A.appointment_id,

    P.full_name AS patient_name,
    D.full_name AS doctor_name,

    A.appointment_date,
    A.notes,
	A.status

FROM Appointments A

INNER JOIN Patients P
    ON A.patient_id = P.patient_id

INNER JOIN Doctors D
    ON A.doctor_id = D.doctor_id

WHERE A.status = 'Completed';
GO
select top 1000 * from CompletedAppointmentsView;

CREATE VIEW PatientMedicalHistoryView
AS

SELECT
    P.patient_id,
    P.full_name AS patient_name,

    D.full_name AS doctor_name,

    MR.diagnosis,
    MR.treatment,
    MR.visit_notes,
    MR.created_at

FROM Medical_Records MR

INNER JOIN Patients P
    ON MR.patient_id = P.patient_id

INNER JOIN Doctors D
    ON MR.doctor_id = D.doctor_id;
GO
SELECT TOP 100 *
FROM PatientMedicalHistoryView;

CREATE VIEW DepartmentDoctorsView
AS

SELECT
    D.doctor_id,
    D.full_name,
    D.specialization,
    D.salary,

    DP.department_name,
    DP.location

FROM Doctors D

INNER JOIN Departments DP
    ON D.department_id = DP.department_id;
GO
select * from DepartmentDoctorsView;

CREATE VIEW DailyAppointmentsSummary
AS

SELECT
    CAST(appointment_date AS DATE) AS appointment_day,

    COUNT(*) AS total_appointments,

    SUM(
        CASE
            WHEN status = 'Completed' THEN 1
            ELSE 0
        END
    ) AS completed_appointments,

    SUM(
        CASE
            WHEN status = 'Cancelled' THEN 1
            ELSE 0
        END
    ) AS cancelled_appointments

FROM Appointments

GROUP BY CAST(appointment_date AS DATE);
GO
select * from DailyAppointmentsSummary;