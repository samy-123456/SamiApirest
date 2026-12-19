-- 19/12/2026: guarda el enlace del último QR de cada mesa.
-- Ejecutar una sola vez en la base de datos del restaurante.
ALTER TABLE Mesas ADD COLUMN UrlQr VARCHAR(512) NULL;
