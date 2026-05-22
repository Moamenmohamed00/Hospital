CREATE FUNCTION GetPatientAge
(
    @date_of_birth DATE
)
RETURNS INT
AS
BEGIN

    DECLARE @age INT;

    SET @age =
        DATEDIFF(YEAR, @date_of_birth, GETDATE());

    RETURN @age;

END;
GO
SELECT
    full_name,
    dbo.GetPatientAge(date_of_birth) AS age
FROM Patients;

CREATE FUNCTION CalculateTotalBills
(
    @patient_id INT
)

RETURNS DECIMAL(10,2)
AS
BEGIN

    DECLARE @total DECIMAL(10,2);

    SELECT
        @total = ISNULL(SUM(total_amount), 0)
    FROM Bills
    WHERE patient_id = @patient_id;

    RETURN @total;

END;
GO
SELECT
    patient_id,
    dbo.CalculateTotalBills(patient_id) AS total_bills
FROM Patients;

CREATE FUNCTION CountDoctorAppointments
(
    @doctor_id INT
)

RETURNS INT
AS
BEGIN

    DECLARE @count INT;

    SELECT
        @count = COUNT(*)
    FROM Appointments
    WHERE doctor_id = @doctor_id;

    RETURN @count;

END;
GO
SELECT
    doctor_id,
    full_name,
    dbo.CountDoctorAppointments(doctor_id) AS total_appointments
FROM Doctors;

CREATE FUNCTION GetPatientAppointments
(
    @patient_id INT
)

RETURNS TABLE
AS

RETURN
(
    SELECT
        A.appointment_id,
        D.full_name AS doctor_name,
        A.appointment_date,
        A.status,
        A.notes

    FROM Appointments A
    INNER JOIN Doctors D
        ON A.doctor_id = D.doctor_id

    WHERE A.patient_id = @patient_id
);
GO
SELECT *
FROM dbo.GetPatientAppointments(1);

CREATE FUNCTION GetDoctorPatients
(
    @doctor_id INT
)

RETURNS TABLE
AS

RETURN
(
    SELECT DISTINCT
        P.patient_id,
        P.full_name,
        P.phone_number,
        P.blood_type

    FROM Patients P
    INNER JOIN Appointments A
        ON P.patient_id = A.patient_id

    WHERE A.doctor_id = @doctor_id
);
GO
SELECT *
FROM dbo.GetDoctorPatients(5);