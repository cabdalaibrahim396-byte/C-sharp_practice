CREATE DATABASE shopee;

Use shopee;


CREATE TABLE Shop
(
    ItemId   INT IDENTITY(1,1) PRIMARY KEY,   
    ItemName VARCHAR(50) NOT NULL,            
    Price    DECIMAL(10,2) NOT NULL,          
    Quantity INT NOT NULL                     
);



INSERT INTO Shop (ItemName, Price, Quantity) VALUES ('baris 5kg', 12.50, 40);
INSERT INTO Shop (ItemName, Price, Quantity) VALUES ('sokor 1kg', 2.00, 100);
INSERT INTO Shop (ItemName, Price, Quantity) VALUES ('saliid 1L', 1.50, 60);