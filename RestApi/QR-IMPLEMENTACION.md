# Mesas y pedidos con QR

## Estado

La API resuelve el número de mesa del QR a su identificador, valida los platos y guarda sus precios. El administrador crea mesas y descarga imágenes PNG. La cocina consulta pedidos activos y avanza sus estados hasta Finalizado. La carta pública recibe el número desde el enlace.

## Preparación

1. Hacer una copia de seguridad y ejecutar una sola vez Database/20261219_observacion.sql sobre la base de datos correcta. El script agrega la columna nullable Observacion a Pedidos.
2. Configurar App__UrlMenu con la dirección pública completa de la ruta /menu del frontend. En desarrollo se usa http://localhost:4200/menu si no se configura. Para escanear desde un teléfono, la dirección debe ser accesible desde ese teléfono.
3. Configurar la conexión y JWT mediante los secretos habituales. Compilar y publicar la API antes de usar el frontend actualizado. En el frontend, las direcciones de API siguen apuntando a https://restaurante1itq.runasp.net.
4. Iniciar sesión como Administrador, crear una mesa y descargar su QR. Escanearlo sin iniciar sesión, agregar platos y enviar el pedido. Iniciar sesión como Cocina para abrir el panel y finalizar el pedido.

## Comprobación

Verificar que el total del pedido coincida con los precios guardados en el menú y que el número mostrado corresponda a la mesa. Un número inexistente debe devolver 404. Las rutas de administración requieren un token de Administrador y el avance de estado requiere Cocina o Administrador.
