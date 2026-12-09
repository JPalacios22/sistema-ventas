namespace VentasSistema.Api.Modulos.Reportes.Servicios;

public class LimiteConsultasReportes
{
    private readonly object sincronizacion = new();
    private readonly Dictionary<long, Queue<DateTime>> consultas = [];
    public bool Admitir(long usuario, DateTime ahora)
    {
        lock (sincronizacion)
        {
            if (!consultas.TryGetValue(usuario, out var cola)) consultas[usuario] = cola = new();
            while (cola.TryPeek(out var fecha) && fecha <= ahora.AddMinutes(-1)) cola.Dequeue();
            if (cola.Count >= 30) return false;
            cola.Enqueue(ahora);
            return true;
        }
    }
}
