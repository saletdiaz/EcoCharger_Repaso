INSERT INTO Stations (Name, Adress, Latitude, Longitude, IsActive) VALUES
('Plaza Mar 2', 'Av. de Denia', '38.354386602402045', '-0.47283118960252013', 'True'),
('CC/ Gran Via', 'C. José García Sellés', '38.36714269716423', '-0.4692681790890917', 'True');
GO 


------------------------------------------------------------
-- Cargadores
------------------------------------------------------------
INSERT INTO Chargers (Type, MaxPower, IsOccupied, StationId) VALUES
(0, 350, 'True', 1),
(1, 250, 'False', 1),
(2, 350, 'False', 2),
(3, 250, 'False', 2);
GO