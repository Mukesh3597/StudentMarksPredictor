CREATE DATABASE StudentDB;

USE StudentDB;

CREATE TABLE PlacementData
(
    Id INT PRIMARY KEY IDENTITY,
    CGPA FLOAT,
    Internships INT,
    PredictedSalary FLOAT
);