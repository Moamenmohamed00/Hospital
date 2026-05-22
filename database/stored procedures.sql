CREATE PROCEDURE AddNewPatient
(
    @full_name VARCHAR(100),
    @date_of_birth DATE,
    @gender VARCHAR(10),
    @phone_number VARCHAR(20),
    @address VARCHAR(255),
    @national_id VARCHAR(20),
    @blood_type VARCHAR(5)
)

AS
BEGIN

    SET NOCOUNT ON;

    -- Check if national ID already exists
    IF EXISTS (
        SELECT 1
        FROM Patients
        WHERE national_id = @national_id
    )
    BEGIN
        PRINT 'Patient with this National ID already exists.';
        RETURN;
    END

    -- Insert new patient
    INSERT INTO Patients
    (
        full_name,
        date_of_birth,
        gender,
        phone_number,
        address,
        national_id,
        blood_type
    )
    VALUES
    (
        @full_name,
        @date_of_birth,
        @gender,
        @phone_number,
        @address,
        @national_id,
        @blood_type
    );

    PRINT 'Patient added successfully.';

END;
GO

EXEC AddNewPatient
    @full_name = 'Ahmed Mohamed',
    @date_of_birth = '1999-05-10',
    @gender = 'Male',
    @phone_number = '01012345678',
    @address = 'Cairo',
    @national_id = '30205151234567',
    @blood_type = 'A+';

CREATE PROCEDURE BookAppointment
(
    @patient_id INT,
    @doctor_id INT,
    @appointment_date DATETIME,
    @notes VARCHAR(255)
)

AS
BEGIN

    SET NOCOUNT ON;

    -- Check patient exists
    IF NOT EXISTS (
        SELECT 1
        FROM Patients
        WHERE patient_id = @patient_id
    )
    BEGIN
        PRINT 'Patient does not exist.';
        RETURN;
    END

    -- Check doctor exists
    IF NOT EXISTS (
        SELECT 1
        FROM Doctors
        WHERE doctor_id = @doctor_id
    )
    BEGIN
        PRINT 'Doctor does not exist.';
        RETURN;
    END

    -- Prevent overlapping appointments
    IF EXISTS (
        SELECT 1
        FROM Appointments
        WHERE doctor_id = @doctor_id
        AND appointment_date = @appointment_date
        AND status = 'Scheduled'
    )
    BEGIN
        PRINT 'Doctor already has an appointment at this time.';
        RETURN;
    END

    -- Insert appointment
    INSERT INTO Appointments
    (
        patient_id,
        doctor_id,
        appointment_date,
        status,
        notes
    )
    VALUES
    (
        @patient_id,
        @doctor_id,
        @appointment_date,
        'Scheduled',
        @notes
    );

    PRINT 'Appointment booked successfully.';

END;
GO

CREATE PROCEDURE GenerateBill
(
    @patient_id INT,
    @total_amount DECIMAL(10,2)
)

AS
BEGIN

    SET NOCOUNT ON;

    INSERT INTO Bills
    (
        patient_id,
        total_amount,
        payment_status
    )
    VALUES
    (
        @patient_id,
        @total_amount,
        'Unpaid'
    );

    PRINT 'Bill generated successfully.';

END;
GO

CREATE PROCEDURE GetDoctorSchedule
(
    @doctor_id INT
)
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        A.appointment_id,
        P.full_name AS patient_name,
        A.appointment_date,
        A.status,
        A.notes

    FROM Appointments A
    INNER JOIN Patients P
        ON A.patient_id = P.patient_id

    WHERE A.doctor_id = @doctor_id

    ORDER BY A.appointment_date;

END;
GO

CREATE PROCEDURE SearchPatient
(
    @keyword VARCHAR(100)
)

AS
BEGIN

    SET NOCOUNT ON;

    SELECT *
    FROM Patients
    WHERE
        full_name LIKE '%' + @keyword + '%'
        OR national_id LIKE '%' + @keyword + '%';

END;
GO