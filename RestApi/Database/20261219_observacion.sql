-- 19/12/2026: guarda la nota del cliente para que cocina pueda leerla.
-- Ejecutar una sola vez en la base de datos del restaurante antes de publicar la API.
ALTER TABLE Pedidos ADD COLUMN Observacion VARCHAR(200) NULL;
