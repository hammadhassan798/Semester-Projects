CREATE DATABASE class;
USE class;
CREATE TABLE student(
id INT PRIMARY KEY,
name varchar(50),
age INT NOT NULL
);
INSERT INTO student VALUES(1,'hammad hassan',20);
INSERT INTO student VALUES(2,'ahmad',10);
INSERT INTO student VALUES(10,'hammad hassan',20);

SELECT *FROM student WHERE id=1;
