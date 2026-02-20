
use StudentManagement
INSERT INTO Role (RoleName)
VALUES ('Invigilator'), ('Student');

select * from users

CREATE TABLE Role (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName VARCHAR(20) NOT NULL UNIQUE 
);
select * from Student
CREATE TABLE Student (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,

    RollNumber AS RIGHT('10000' + CAST(StudentId AS VARCHAR(5)),5) PERSISTED UNIQUE,

    Name VARCHAR(30) NOT NULL,


    UserId INT UNIQUE,
    IsActive BIT DEFAULT 1,

    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

ALTER TABLE Student
ADD 
    Gender VARCHAR(10) NULL,
    DateOfBirth DATE NULL,
    Email VARCHAR(100) NULL,
    Phone VARCHAR(15) NULL,
    Address VARCHAR(200) NULL;

CREATE TABLE Subject (
    SubjectId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName VARCHAR(50) NOT NULL UNIQUE
);
INSERT INTO Student (Name, UserId)
VALUES 
('Anju', 2),
('Ram', 3),
('Shibu', 4);
CREATE TABLE StudentMarks (
    StudentMarkId INT IDENTITY(1,1) PRIMARY KEY,

    StudentId INT NOT NULL,
    SubjectId INT NOT NULL,

    Marks INT NOT NULL CHECK (Marks BETWEEN 1 AND 100),

    FOREIGN KEY (StudentId) REFERENCES Student(StudentId),
    FOREIGN KEY (SubjectId) REFERENCES Subject(SubjectId),

    CONSTRAINT UQ_Student_Subject UNIQUE (StudentId, SubjectId)
);
INSERT INTO StudentMarks (StudentId, SubjectId, Marks)
VALUES
(1,1,85),
(1,2,78),
(1,3,90),
(1,4,88),
(1,5,92);

INSERT INTO StudentMarks (StudentId, SubjectId, Marks)
VALUES
(2,1,70),
(2,2,75),
(2,3,80),
(2,4,65),
(2,5,72);


INSERT INTO StudentMarks (StudentId, SubjectId, Marks)
VALUES
(3,1,95),
(3,2,89),
(3,3,93),
(3,4,87),
(3,5,90);
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Passwords VARCHAR(200) NOT NULL,
    RoleId INT NOT NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RoleId) REFERENCES Role(RoleId)
);


-- Invigilators
INSERT INTO Users (Username, Passwords, RoleId)
VALUES 
('staff', 'staff@123', 1);

-- Students
INSERT INTO Users (Username, Passwords, RoleId)
VALUES 
('Anju', 'Anju@123', 2),
('Ram', 'Ram@123', 2),
('Shibu', 'Shibu@123', 2);

select * from Subject

INSERT INTO Subject (SubjectName)
VALUES ('Maths'),
       ('Physics'),
       ('Chemistry'),
       ('English'),
       ('Programming');


==============sp=====================
ALTER PROCEDURE sp_GetAllStudents
AS
BEGIN
    SELECT 
        StudentId,
        RollNumber,
        Name,
        Gender,
        DateOfBirth,
        Email,
        Phone,
        Address
    FROM Student
    WHERE IsActive = 1
END

exec sp_GetAllStudents
================================
CREATE OR ALTER PROCEDURE sp_GetStudentMarksById
    @StudentId INT
AS
BEGIN
    SELECT 
        s.StudentId,
        s.Name,
        s.RollNumber,
        sub.SubjectName,
        m.Marks   -- ? correct column name
    FROM StudentMarks m
    INNER JOIN Student s ON s.StudentId = m.StudentId
    INNER JOIN Subject sub ON sub.SubjectId = m.SubjectId
    WHERE s.StudentId = @StudentId
END
================================
CREATE PROCEDURE sp_UpdateStudent
    @StudentId INT,
    @Name VARCHAR(30),
    @Gender VARCHAR(10),
    @DateOfBirth DATE,
    @Email VARCHAR(100),
    @Phone VARCHAR(15),
    @Address VARCHAR(200)
AS
BEGIN
    UPDATE Student
    SET
        Name = @Name,
        Gender = @Gender,
        DateOfBirth = @DateOfBirth,
        Email = @Email,
        Phone = @Phone,
        Address = @Address
    WHERE StudentId = @StudentId
END


CREATE PROCEDURE sp_GetMarksByUserId
    @UserId INT
AS
BEGIN
    SELECT 
        s.StudentId,
        s.Name,
        s.RollNumber,
        sub.SubjectName,
        m.Marks
    FROM Student s
    INNER JOIN StudentMarks m ON s.StudentId = m.StudentId
    INNER JOIN Subject sub ON sub.SubjectId = m.SubjectId
    WHERE s.UserId = @UserId
END