
USE GymManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. DELETE EXISTING RECORDS

    DELETE FROM dbo.Bookings;
    DELETE FROM dbo.FitnessClasses;
    DELETE FROM dbo.Members;
    DELETE FROM dbo.Trainers;
    DELETE FROM dbo.Memberships;

    -- 2. RESET IDENTITY COUNTERS

    DBCC CHECKIDENT ('dbo.Bookings', RESEED, 0);
    DBCC CHECKIDENT ('dbo.FitnessClasses', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Members', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Trainers', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Memberships', RESEED, 0);

    -- 3. INSERT MEMBERSHIPS

    SET IDENTITY_INSERT dbo.Memberships ON;

    INSERT INTO dbo.Memberships
        (MembershipId, Tier, Price)
    VALUES
        (1, 'Bronze', 25.00),
        (2, 'Silver', 40.00),
        (3, 'Gold', 60.00);

    SET IDENTITY_INSERT dbo.Memberships OFF;

    -- 4. INSERT TRAINERS

    INSERT INTO dbo.Trainers
        (FirstName, LastName, Specialization)
    VALUES
        ('James', 'Wilson', 'Strength Training'),
        ('Sarah', 'Johnson', 'Yoga'),
        ('Michael', 'Brown', 'Cardio'),
        ('Emily', 'Davis', 'Pilates');

    -- 5. INSERT MEMBERS

    INSERT INTO dbo.Members
        (FirstName, LastName, Age, Email, MembershipId)
    VALUES
        ('John', 'Smith', 25, 'john.smith@example.com', 1),
        ('Emma', 'Wilson', 30, 'emma.wilson@example.com', 1),
        ('Liam', 'Taylor', 22, 'liam.taylor@example.com', 1),
        ('Olivia', 'Martin', 28, 'olivia.martin@example.com', 1),
        ('Noah', 'Anderson', 35, 'noah.anderson@example.com', 1),

        ('Ava', 'Thomas', 27, 'ava.thomas@example.com', 2),
        ('Ethan', 'Jackson', 32, 'ethan.jackson@example.com', 2),
        ('Sophia', 'White', 24, 'sophia.white@example.com', 2),
        ('Lucas', 'Harris', 40, 'lucas.harris@example.com', 2),
        ('Isabella', 'Clark', 29, 'isabella.clark@example.com', 2),

        ('Mason', 'Lewis', 31, 'mason.lewis@example.com', 3),
        ('Mia', 'Robinson', 26, 'mia.robinson@example.com', 3),
        ('Logan', 'Walker', 38, 'logan.walker@example.com', 3),
        ('Charlotte', 'Young', 23, 'charlotte.young@example.com', 3),
        ('James', 'Allen', 34, 'james.allen@example.com', 3);

    -- 6. INSERT FITNESS CLASSES

    INSERT INTO dbo.FitnessClasses
        (ClassName, [Date], [Time], Capacity, TrainerId)
    VALUES
        ('Strength Training', '2026-12-01', '09:00', 12, 1),
        ('Morning Yoga',      '2026-12-02', '10:00', 15, 2),
        ('Cardio Blast',      '2026-12-03', '11:00', 12, 3),
        ('Pilates Basics',    '2026-12-04', '13:00', 10, 4),
        ('Weight Training',   '2026-12-05', '09:00', 12, 1),
        ('Evening Yoga',      '2026-12-06', '17:00', 15, 2),
        ('HIIT Workout',      '2026-12-07', '16:00', 12, 3),
        ('Pilates Advanced',  '2026-12-08', '14:00', 10, 4);

    -- 7. INSERT BOOKINGS

    INSERT INTO dbo.Bookings
        (MemberId, FitnessClassId)
    VALUES
        (1, 1),
        (2, 1),
        (3, 1),
        (4, 2),
        (5, 2),
        (6, 3),
        (7, 3),
        (8, 3),
        (9, 4),
        (10, 4),
        (11, 5),
        (12, 5),
        (13, 5),
        (14, 6),
        (15, 6),
        (1, 7),
        (4, 7),
        (7, 7),
        (2, 8),
        (5, 8);

    COMMIT TRANSACTION;

    PRINT 'GymManagementDB sample data inserted successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    BEGIN TRY
        SET IDENTITY_INSERT dbo.Memberships OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    THROW;

END CATCH;
GO

-- 8. VERIFY RECORD COUNTS

SELECT 'Memberships' AS TableName, COUNT(*) AS Total
FROM dbo.Memberships
UNION ALL
SELECT 'Members', COUNT(*) FROM dbo.Members
UNION ALL
SELECT 'Trainers', COUNT(*) FROM dbo.Trainers
UNION ALL
SELECT 'FitnessClasses', COUNT(*) FROM dbo.FitnessClasses
UNION ALL
SELECT 'Bookings', COUNT(*) FROM dbo.Bookings;

-- 9. VERIFY MEMBERSHIP DISTRIBUTION

SELECT
    ms.MembershipId,
    ms.Tier,
    ms.Price,
    COUNT(m.MemberId) AS TotalMembers
FROM dbo.Memberships ms
LEFT JOIN dbo.Members m
    ON ms.MembershipId = m.MembershipId
GROUP BY
    ms.MembershipId,
    ms.Tier,
    ms.Price
ORDER BY ms.MembershipId;

-- 10. VERIFY CLASS BOOKINGS

SELECT
    fc.ClassName,
    fc.Capacity,
    COUNT(b.BookingId) AS TotalBookings,
    t.FirstName + ' ' + t.LastName AS Trainer
FROM dbo.FitnessClasses fc
INNER JOIN dbo.Trainers t
    ON fc.TrainerId = t.TrainerId
LEFT JOIN dbo.Bookings b
    ON fc.FitnessClassId = b.FitnessClassId
GROUP BY
    fc.FitnessClassId,
    fc.ClassName,
    fc.Capacity,
    t.FirstName,
    t.LastName
ORDER BY fc.FitnessClassId;
