using Microsoft.EntityFrameworkCore;

namespace RestApi.Entidades;

    public class Mesa
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        // 19/12/2026: guarda el enlace usado para el último QR de esta mesa.
        public string? UrlQr { get; set; }
    }

    
 

    