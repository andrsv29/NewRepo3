CREATE DATABASE CollegeWpfDB;
GO
USE CollegeWpfDB;
GO


CREATE TABLE Groups (
    group_id INT PRIMARY KEY IDENTITY(1,1),
    group_name NVARCHAR(50) NOT NULL,
    is_deleted BIT DEFAULT 0
);

CREATE TABLE Students (
    student_id INT PRIMARY KEY IDENTITY(1,1),
    full_name NVARCHAR(100) NOT NULL,
    group_id INT FOREIGN KEY REFERENCES Groups(group_id),
    is_deleted BIT DEFAULT 0
);

CREATE TABLE Teachers (
    teacher_id INT PRIMARY KEY IDENTITY(1,1),
    full_name NVARCHAR(100) NOT NULL,
    is_deleted BIT DEFAULT 0
);

CREATE TABLE Disciplines (
    discipline_id INT PRIMARY KEY IDENTITY(1,1),
    discipline_name NVARCHAR(100) NOT NULL,
    teacher_id INT FOREIGN KEY REFERENCES Teachers(teacher_id),
    is_deleted BIT DEFAULT 0
);

CREATE TABLE Grades (
    grade_id INT PRIMARY KEY IDENTITY(1,1),
    student_id INT FOREIGN KEY REFERENCES Students(student_id),
    discipline_id INT FOREIGN KEY REFERENCES Disciplines(discipline_id),
    grade_value INT NULL,
    is_deleted BIT DEFAULT 0
);


CREATE TABLE Users (
    user_id INT PRIMARY KEY IDENTITY(1,1),
    login NVARCHAR(50) NOT NULL UNIQUE,
    password NVARCHAR(50) NOT NULL,
    role NVARCHAR(20) NOT NULL, 
    owner_id INT NOT NULL 
);
GO


INSERT INTO Groups (group_name) VALUES (N'ИС-31'), (N'П-21');
INSERT INTO Teachers (full_name) VALUES (N'Иванов И.И.'), (N'Петров П.П.');
INSERT INTO Students (full_name, group_id) VALUES (N'Алексеев А.', 1), (N'Борисов Б.', 2);
INSERT INTO Disciplines (discipline_name, teacher_id) VALUES (N'Программирование', 1), (N'Базы данных', 1);
INSERT INTO Grades (student_id, discipline_id, grade_value) VALUES (1, 1, 5), (2, 1, 4);



INSERT INTO Users (login, password, role, owner_id) VALUES ('admin', '1234', 'Teacher', 1);

INSERT INTO Users (login, password, role, owner_id) VALUES ('stud1', '1234', 'Student', 1);
GO