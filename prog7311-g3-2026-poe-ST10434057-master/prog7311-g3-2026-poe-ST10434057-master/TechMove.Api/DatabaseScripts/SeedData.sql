INSERT INTO Clients (Name, ContactDetails, Region)
VALUES
('Matteo Damilano', 'matteo@email.com', 'Gauteng'),
('Global Freight SA', 'contact@globalfreight.co.za', 'Western Cape'),
('Cape Export Hub', 'support@capeexport.co.za', 'Eastern Cape');

INSERT INTO Contracts
(ClientId, StartDate, EndDate, Status, ServiceLevel, IsSignedByClient, SignedByName, SignedAt)
VALUES
(1, '2026-04-21', '2027-04-21', 'Active', 'Standard', 1, 'Matteo Damilano', '2026-04-21'),
(2, '2026-05-01', '2027-05-01', 'Active', 'Premium', 1, 'Global Freight SA', '2026-05-01'),
(3, '2026-06-15', '2027-06-15', 'Draft', 'International Freight', 0, NULL, NULL);
