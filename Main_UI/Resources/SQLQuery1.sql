

Create Table Users(
	Id int primary KEY identity(1,1),
	UserName varchar(10),
	Email varchar(30),
	Password varchar(16),
	Hint varchar(30),
	Flag Char(1)
);

ALTER TABLE Users ADD ProfilePicturePath VARCHAR(255);

ALTER TABLE Users
ALTER COLUMN UserName VARCHAR(50);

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

CREATE TABLE Games (
    G_Id INT PRIMARY KEY IDENTITY(1,1),
    G_Title VARCHAR(20),
    G_Price FLOAT(7),
    G_ReleaseDate DATE,
    G_Size FLOAT(5),
    Image VARCHAR(255), 
    D_Id INT,
    FOREIGN KEY (D_Id) REFERENCES Dev_Users(D_Id)
);


drop table Games

Create Table Library_Games(
	L_Id INT,
	G_Id INT,
	FOREIGN KEY (L_Id) REFERENCES G_Library(L_Id),
	FOREIGN KEY (G_Id) REFERENCES Games(G_Id)

);

INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, D_Id)
VALUES ('Mortal Kombat', 59.99, '2015-4-7', 25.5, 'Resources/Game_Images/Mortal_Kombat.png', 2);

Insert into Library_Games(L_Id,G_Id)
Values(1,1)





