Create Table Regular_User(
	RE_Id int primary KEY identity(1,1),
	UserName varchar(10),
	Email varchar(30),
	Password varchar(16),
	Hint varchar(30)
);

select * from Regular_User

Create Table Dev_User(
	RE_Id int primary KEY identity(1,1),
	UserName varchar(10),
	Email varchar(30),
	Password varchar(16),
	Hint varchar(30)
);

Create Table Admin_User(
	
	UserName varchar(10),
	Password varchar(16),
	
);



