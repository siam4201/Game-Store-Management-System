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
	Ban Char(1) default 'F'
);



INSERT INTO Users (UserName, Email, Password, Hint, ProfilePicturePath, userType)
VALUES 
('AliceUser', 'alice@example.com', 'pass1234', 'Pet name?', 'path/alice.jpg', 'User'),
('BobUser', 'bob@example.com', 'bobpass12', 'Fav food?', 'path/bob.jpg', 'User');

-- Insert 2 Devs
INSERT INTO Users (UserName, Email, Password, Hint, ProfilePicturePath, userType)
VALUES 
('CharlieDev', 'charlie@example.com', 'charlie12', 'First school?', 'path/charlie.jpg', 'Dev'),
('DianaDev', 'diana@example.com', 'diana123', 'Fav game?', 'path/diana.jpg', 'Dev');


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


INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, Id, Description)
VALUES 
('Space War', 19.99, '2023-05-10', 2.5, 'img/spacewar.jpg', 3, 'A sci-fi shooter game.'),
('Puzzle Quest', 9.99, '2022-11-15', 1.2, 'img/puzzlequest.jpg', 4, 'A challenging puzzle adventure.');

--for the Image add something that exists in your device

Create table G_Genre(
   G_Id INT,
   Genre1 varchar(10),
   Genre2 varchar(10),
   Genre3 varchar(10)
   FOREIGN KEY (G_Id) REFERENCES Games(G_Id)

);

INSERT INTO G_Genre (G_Id, Genre1, Genre2, Genre3)
VALUES 
(1, 'Sci-fi', 'FPS', NULL),
(2, 'Puzzle', 'Adventure', 'Action');



Create Table Games_Library(
	Id INT,
	G_Id INT,
	FOREIGN KEY (G_Id) REFERENCES Games(G_Id),
	FOREIGN KEY (Id) REFERENCES Users(Id)

);

INSERT INTO Games_Library (Id, G_Id)
VALUES 
(1, 1),
(2, 2);


CREATE TABLE Friends(
	F_ID INT,
	U_ID INT,
	FOREIGN KEY (F_ID) REFERENCES Users(Id),
	FOREIGN KEY (U_ID) REFERENCES Users(Id),
	M_Last_Text varchar(MAX),
	U_Last_Text varchar(MAX)
);


select * from Friends

INSERT INTO Friends (F_ID, U_ID, M_Last_Text, U_Last_Text)
VALUES 
(1, 2, 'See you online!', 'Sure!'),
(2, 3, 'New game?', 'Yeah, check it!');


