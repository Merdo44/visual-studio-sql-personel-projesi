create database PersonelDB
use PersonelDB
CREATE TABLE Personeller(
ID int primary key identity(1,1),
BirimID int,
Ad nvarchar(30),
Soyad nvarchar(30),
girisTarihi date,
cikisTarihi date,
Durum BIT
)

create table Birim(
BirimID int primary key identity(1,1),
Ad nvarchar(30),
)

alter table Personeller
add constraint FKPersonellerBirim FOREIGN KEY (BirimID) references Birim(BirimID)

INSERT INTO Birim (Ad) VALUES ('Muhasebe'), ('Ýnsan Kaynaklarý'),('Bilgi Ýþlem'),('Ýþ Güvenliði'),('Müdür');

INSERT INTO Personeller (BirimID, Ad, Soyad, girisTarihi, cikisTarihi, Durum)
VALUES (1, 'Atakan', 'Korkmaz', '2025-06-02', NULL, 1);

INSERT INTO Personeller (BirimID, Ad, Soyad, girisTarihi, cikisTarihi, Durum)
VALUES (5, 'Mert ali', 'Yýlmaz', '2025-06-02', NULL, 1);

INSERT INTO Personeller (BirimID, Ad, Soyad, girisTarihi, cikisTarihi, Durum)
VALUES (4, 'Mustafa', 'Sözen', '2025-06-02', NULL, 1);