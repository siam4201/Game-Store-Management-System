

Create Table Users(
	Id int primary KEY identity(1,1),
	UserName varchar(10),
	Email varchar(30),
	Password varchar(16),
	Hint varchar(30),
	Flag Char(1)
);

select * from Users

Drop Table Users

CREATE TABLE G_Library (
    L_Id INT PRIMARY KEY identity(1,1),  
);

CREATE TABLE Regular_Users (
    RE_Id INT PRIMARY KEY,
	L_Id INT,
    FOREIGN KEY (RE_Id) REFERENCES Users(Id),
	FOREIGN KEY (L_Id) REFERENCES G_Library(L_Id)
);

CREATE TABLE Dev_Users (
    D_Id INT PRIMARY KEY,
	L_Id INT,
    FOREIGN KEY (D_Id) REFERENCES Users(Id),
	FOREIGN KEY (L_Id) REFERENCES G_Library(L_Id)
);





SELECT U.*, R.*
FROM Users U
JOIN Regular_Users R ON U.Id = R.RE_Id;

SELECT U.*, D.*
FROM Users U
JOIN Dev_Users D ON U.Id = D.D_Id;







