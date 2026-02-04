-- Insert Country
INSERT INTO Countries(CountryName)
VALUES('India') , ('Thailand') , ('Nepal') , ('Japan')
-- Insert Country

-- Insert State
INSERT INTO States(StateName , CountryId)
VALUES ('Gujarat',1) ,('Panjab' ,1) , ('Maharastra',1) , ('Assam' , 1) ,('Manipur',1) , ('Kashmir',1),
('Bangkok',2) , ('Ching Mai',2) , ('Krabi',2) , ('Phra Nakhon',2) ,('Phetchburi',2) , ('Surat Thani',2),
('Phokhra',3) , ('Janakpur',3) , ('Koshi',3) , ('Hetahda',3) , ('Gorkha',3) , ('Biratnagar',3),
('Chiba',4) , ('Hpkkaido',4) , ('Akita',4) , ('Ibaraki',4) , ('Ishikawa',4) , ('Shikoku',4)
-- Insert State

--Insert City
INSERT INTO Cities(CityName ,StateId)
VALUES ('Surat',1) , ('Gandhinagar',1) , ('Ahemdabad',1),
('Moga',2) , ('Jalandhar',2) , ('Bathinda',2),
('Pune',3), ('Nagpur',3) , ('Mumbai',3),
('Jorhat',4) , ('Bongaigaon',4) , ('Guwahati',4),
('Ukhrul',5) , ('Chirachandpur',5) , ('Tameglong',5),
('Srinagar',6) , ('Kulgam',6) , ('Akhnoor',6),
('Siam Paragon',7) , ('Khaosan Road',7) , ('Chatuchak',7),
('Chiang Rai',8) , ('Wat Phra Singh',8) , ('Bo Sang Umbrella Village',8),
('Nuea Khlong',9) , ('Khlong Thom',9) , ('Plan Phraya' ,9),
('Pal Pak' ,10) , ('Uthen' ,10) , ('Phanom' ,10),
('Cha am' ,11) , ('Ban Lean' , 11) , ('Kaeng Krachan' , 11),
('Ko samui' , 12) , ('Ban Ta Khun' ,12) , ('Don Sak' , 12),
('Tal Brahi Mandi' ,13) , ('Sarangkot' ,13) , ('Phewa Lake' ,13),
('Kathmandu' ,14) , ('Lalitpur' ,14) , ('Bharatput' ,14),
('Damak' , 15) ,('Birtamod' ,15) , ('Dharan' ,15),
('Makwanpur' ,16) , ('Itahari' ,16) , ('Ghorahi' ,16),
('Barpak Sulikot' ,17) , ('Siranchowk' ,17) ,('Dharche' , 17),
('Banepa' ,18) , ('Bhaktaput' ,18) , ('Tulsipur' ,18),
('Funabashi' , 19) , ('Matsudo' ,19) , ('Ichikawa' ,19),
('Sapporo' ,20) , ('Asahikawa' ,20) , ('Kushiro' ,20),
('Daisen' , 21) , ('Kazuno' ,21) , ('Katagmi' ,21),
('Tsukabu' ,22) , ('Hitachi' ,22) , ('Tsuchiura' ,22),
('Komatsu', 23) , ('Kaga' ,23) , ('Kanazawa' ,23),
('Takamatsu' ,24) , ('Kochi' ,24) ,('Tokushima' ,24)
--Insert City


SELECT *
FROM Cities