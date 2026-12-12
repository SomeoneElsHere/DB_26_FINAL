CREATE DATABASE db_1;
#Create user
CREATE TABLE db_1.user_
(
Fname VARCHAR(50) NOT NULL,
Mname VARCHAR(50) DEFAULT NULL,
Lname VARCHAR(50) NOT NULL,
Email VARCHAR(254) PRIMARY KEY NOT NULL,
Sex CHAR DEFAULT NULL,
Age INT DEFAULT NULL,
CONSTRAINT User_chk_Sex CHECK (user_.Sex = 'F' OR user_.Sex = 'M' OR user_.Sex = 'N')
);
#Create Computer
CREATE TABLE  db_1.computer_
(
OS VARCHAR(70) DEFAULT NULL,
IP_Addr VARCHAR(16) DEFAULT '0.0.0.0',
Computer_ID VARCHAR(254) PRIMARY KEY NOT NULL
);
#Create Preferences
CREATE TABLE db_1.preferences_
(
Genres VARCHAR(64) NOT NULL,
Prefer_ID VARCHAR(254) PRIMARY KEY NOT NULL
);
#Create Related_To
CREATE TABLE db_1.related_To
(
User_Email VARCHAR(254) NOT NULL,
Reference_Email VARCHAR(254) NOT NULL,
CONSTRAINT fk_User_Email FOREIGN KEY(User_Email) REFERENCES user_(Email),
CONSTRAINT fk_Reference_Email FOREIGN KEY(Reference_Email) REFERENCES
user_(Email)
);