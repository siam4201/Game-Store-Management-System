Create Table Users(
	Id int primary KEY identity(1,1),
	UserName varchar(50),
	Email varchar(30),
	Password varchar(16),
	Hint varchar(30),
	Flag Char(1) default 'T',
	ProfilePicturePath VARCHAR(255),
	userType Varchar(20),
	Wallet Float default 0,
	Ban Char(1) default 'T'
);



select * from users

update Users set ProfilePicturePath = 'C:\Users\siams\Downloads\Gamestore\Main_UI\Resources\Profile_Picture\Pancake.jpg' where Id = 2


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
	Description VARCHAR(255),
	G_Flag Char(1) default 'T'
);

select * from games

update games set G_flag = 'T' where G_Id IN(1,2,5,7,11,15)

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



Create Table Games_Library(
	Id INT,
	G_Id INT,
	FOREIGN KEY (G_Id) REFERENCES Games(G_Id),
	FOREIGN KEY (Id) REFERENCES Users(Id)

);


select * from Games_Library




CREATE TABLE Friends(
	F_ID INT,
	U_ID INT,
	FOREIGN KEY (F_ID) REFERENCES Users(Id),
	FOREIGN KEY (U_ID) REFERENCES Users(Id),
	M_Last_Text varchar(MAX),
	U_Last_Text varchar(MAX)
);

select * from users

insert into Friends(F_ID,U_ID,M_Last_Text,U_Last_Text) values('4','3','Hello','Hello')
insert into Friends(F_ID,U_ID,M_Last_Text,U_Last_Text) values('3','4','Hello','Hello')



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


