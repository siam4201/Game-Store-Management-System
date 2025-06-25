Create Table Users(
	Id int primary KEY identity(1,1),
	UserName varchar(50),
	Email varchar(30),
	Password varchar(16),
	Hint varchar(30),
	Flag Char(1),
	ProfilePicturePath VARCHAR(255),
	userType Varchar(20),
	Wallet Float default 0
);



select * from Users

update Users set wallet = 0

update Users set ProfilePicturePath = 'C:\Users\siams\Downloads\Gamestore\Main_UI\Resources\Profile_Picture\Pancake.jpg' where Id = 3


INSERT INTO Users (UserName, Email, Password, Hint, Flag,userType, ProfilePicturePath)
VALUES ('dev_user1', 'dev1@example.com', 'securepass123', 'first pet name', 'T','User', 'C:\images\dev1.jpg');

CREATE TABLE Games (
    G_Id INT PRIMARY KEY IDENTITY(1,1),
    G_Title VARCHAR(20),
    G_Price FLOAT(7),
    G_ReleaseDate DATE,
    G_Size FLOAT(5),
    Image VARCHAR(255), 
    Id INT,
    FOREIGN KEY (Id) REFERENCES Users(Id),
	Sales INT default 0,
	Description VARCHAR(255)
);

select * from games

delete from games where G_Id = 14



select * from Games

Create table G_Genre(
   G_Id INT,
   Genre1 varchar(10),
   Genre2 varchar(10),
   Genre3 varchar(10)
   FOREIGN KEY (G_Id) REFERENCES Games(G_Id)

);

insert into G_Genre(G_Id,Genre1) values(5,'Action');
insert into G_Genre(G_Id,Genre1,Genre2,Genre3) Values(2,'Action','Adventure','Sci-fi');
insert into G_Genre(G_Id,Genre1,Genre2,Genre3) Values(7,'Action','Adventure','Sci-fi');

delete from G_Genre where G_Id = 6

select * from G_genre
delete from Games_Library 


Create Table Games_Library(
	Id INT,
	G_Id INT,
	FOREIGN KEY (G_Id) REFERENCES Games(G_Id),
	FOREIGN KEY (Id) REFERENCES Users(Id)

);


select * from Games_Library

Games_Library


CREATE TABLE Friends(
	F_ID INT,
	ID INT,
	FOREIGN KEY (ID) REFERENCES Users(Id),
	FOREIGN KEY (F_ID) REFERENCES Users(Id),
);



SELECT U.*, R.*
FROM Users U
JOIN Regular_Users R ON U.Id = R.RE_Id;

SELECT U.*, D.*
FROM Users U
JOIN Dev_Users D ON U.Id = D.D_Id;

select * 
from users

select * from Games_Library
delete from Games_Library where Id =3

INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, Id)
VALUES ('Mortal Kombat', 59.99, '2015-4-7', 25.5, 'Mortal_Kombat.png', 2);
INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, Id)
VALUES ('Titanfall', 49.99, '2016-4-7', 25.5, 'Titanfall2.jpg', 5);
INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, Id)
VALUES ('Injustice', 69.99, '2017-4-7', 50.5, 'Resources\Game_Images\Injustice.jpg', 5);
INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, Id)
VALUES ('Sonic', 39.99, '2003-4-7', 10.5, 'Resources\Game_Images\Sonic.jpg', 2);


select * from Games
delete from games where G_Id = 6



--CREATE TABLE Dev_Users (
   -- D_Id INT PRIMARY KEY,
   -- FOREIGN KEY (D_Id) REFERENCES Users(Id)
--);

--CREATE TABLE Regular_Users (
 --   RE_Id INT PRIMARY KEY,
 --   FOREIGN KEY (RE_Id) REFERENCES Users(Id)
--);


