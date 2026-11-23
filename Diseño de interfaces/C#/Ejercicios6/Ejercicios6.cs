using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Ejercicio01();
        Console.WriteLine();

        Ejercicio02();
        Console.WriteLine();

        Ejercicio03();
        Console.WriteLine();

        Ejercicio04();
        Console.WriteLine();

        Ejercicio05();
    }

    // Ejercicio01
    static void Ejercicio01()
    {
        RegistroVentas registroVentas = new RegistroVentas();
        ServicioRegistro servicioRegistro = new ServicioRegistro();
        ServicioNotificacion servicioNotificacion = new ServicioNotificacion();

        registroVentas.VentaRealizada += servicioRegistro.RegistrarVenta;
        registroVentas.VentaRealizada += servicioNotificacion.EnviarNotificacionVenta;

        registroVentas.ProcesarVenta("Teclado", 25.99);
    }

    // Ejercicio02
    static void Ejercicio02()
    {
        ControlTemperatura control = new ControlTemperatura();
        ServicioAlerta servicioAlerta = new ServicioAlerta();
        ServicioRegistroTemperatura servicioRegistro = new ServicioRegistroTemperatura();

        control.TemperaturaAlta += servicioAlerta.EnviarAlerta;
        control.TemperaturaAlta += servicioRegistro.RegistrarTemperatura;

        control.ComprobarTemperatura(35, 30);
    }

    // Ejercicio03
    static void Ejercicio03()
    {
        GestorBackups gestorBackups = new GestorBackups();
        ServicioNotificacion servicioNotificacion = new ServicioNotificacion();
        ServicioLog servicioLog = new ServicioLog();

        gestorBackups.BackupCompletado += servicioNotificacion.EnviarNotificacionBackup;
        gestorBackups.BackupCompletado += servicioLog.RegistrarBackup;

        gestorBackups.CrearBackup("documentos.txt");
    }

    // Ejercicio04
    static void Ejercicio04()
    {
        SensorMonitoreo sensor = new SensorMonitoreo();
        ServicioAlarma servicioAlarma = new ServicioAlarma();
        ServicioRegistroIncidencias servicioRegistro = new ServicioRegistroIncidencias();

        sensor.AlertaIntruso += servicioAlarma.ActivarAlarma;
        sensor.AlertaIntruso += servicioRegistro.RegistrarIncidencia;

        DateTime horaDeteccion = new DateTime(2026, 11, 23, 22, 30, 0);
        sensor.ComprobarSensor("Ventana del salón", true, horaDeteccion);
    }

    // Ejercicio05
    static void Ejercicio05()
    {
        MonitorEnergia monitor = new MonitorEnergia();
        ServicioNotificacion servicioNotificacion = new ServicioNotificacion();
        ServicioAjusteAutomatizado servicioAjuste = new ServicioAjusteAutomatizado();

        monitor.ConsumoExcesivoDetectado += servicioNotificacion.EnviarAdvertenciaEnergia;
        monitor.ConsumoExcesivoDetectado += servicioAjuste.AjustarDispositivos;

        monitor.ComprobarConsumo(850, 700);
    }
}

class VentaEventArgs : EventArgs
{
    public string Producto { get; set; }
    public double Precio { get; set; }

    public VentaEventArgs(string producto, double precio)
    {
        Producto = producto;
        Precio = precio;
    }
}

class RegistroVentas
{
    public event EventHandler<VentaEventArgs> VentaRealizada;

    public void ProcesarVenta(string producto, double precio)
    {
        Console.WriteLine("Procesando venta...");

        if (VentaRealizada != null)
        {
            VentaRealizada(this, new VentaEventArgs(producto, precio));
        }
    }
}

class ServicioRegistro
{
    private List<string> ventas = new List<string>();

    public void RegistrarVenta(object emisor, VentaEventArgs datos)
    {
        string venta = datos.Producto + " - " + datos.Precio + " euros";
        ventas.Add(venta);
        Console.WriteLine("Venta guardada: " + venta);
    }
}

class ServicioNotificacion
{
    public void EnviarNotificacionVenta(object emisor, VentaEventArgs datos)
    {
        Console.WriteLine("Notificación: se ha vendido " + datos.Producto + ".");
    }

    public void EnviarNotificacionBackup(object emisor, BackupEventArgs datos)
    {
        Console.WriteLine("Notificación: se ha completado el backup de " + datos.NombreArchivo + ".");
    }

    public void EnviarAdvertenciaEnergia(object emisor, EnergiaEventArgs datos)
    {
        Console.WriteLine("Advertencia: consumo actual " + datos.ConsumoActual + ", umbral " + datos.Umbral + ".");
    }
}

class TemperaturaEventArgs : EventArgs
{
    public double TemperaturaActual { get; set; }
    public double Umbral { get; set; }

    public TemperaturaEventArgs(double temperaturaActual, double umbral)
    {
        TemperaturaActual = temperaturaActual;
        Umbral = umbral;
    }
}

class ControlTemperatura
{
    public event EventHandler<TemperaturaEventArgs> TemperaturaAlta;

    public void ComprobarTemperatura(double temperatura, double umbral)
    {
        if (temperatura > umbral)
        {
            if (TemperaturaAlta != null)
            {
                TemperaturaAlta(this, new TemperaturaEventArgs(temperatura, umbral));
            }
        }
    }
}

class ServicioAlerta
{
    public void EnviarAlerta(object emisor, TemperaturaEventArgs datos)
    {
        Console.WriteLine("Alerta: la temperatura es " + datos.TemperaturaActual + " grados.");
    }
}

class ServicioRegistroTemperatura
{
    public void RegistrarTemperatura(object emisor, TemperaturaEventArgs datos)
    {
        Console.WriteLine("Temperatura registrada: " + datos.TemperaturaActual + " grados. Umbral: " + datos.Umbral + ".");
    }
}

class BackupEventArgs : EventArgs
{
    public string NombreArchivo { get; set; }
    public DateTime Fecha { get; set; }

    public BackupEventArgs(string nombreArchivo, DateTime fecha)
    {
        NombreArchivo = nombreArchivo;
        Fecha = fecha;
    }
}

class GestorBackups
{
    public event EventHandler<BackupEventArgs> BackupCompletado;

    public void CrearBackup(string nombreArchivo)
    {
        Console.WriteLine("Creando copia de seguridad...");

        if (BackupCompletado != null)
        {
            BackupCompletado(this, new BackupEventArgs(nombreArchivo, DateTime.Now));
        }
    }
}

class ServicioLog
{
    public void RegistrarBackup(object emisor, BackupEventArgs datos)
    {
        Console.WriteLine("Backup registrado: " + datos.NombreArchivo + " - " + datos.Fecha);
    }
}

class IntrusoEventArgs : EventArgs
{
    public string NombreSensor { get; set; }
    public DateTime HoraDeteccion { get; set; }

    public IntrusoEventArgs(string nombreSensor, DateTime horaDeteccion)
    {
        NombreSensor = nombreSensor;
        HoraDeteccion = horaDeteccion;
    }
}

class SensorMonitoreo
{
    public event EventHandler<IntrusoEventArgs> AlertaIntruso;

    public void ComprobarSensor(string nombreSensor, bool abierto, DateTime hora)
    {
        bool fueraDelHorario = hora.Hour < 8 || hora.Hour >= 20;

        if (abierto && fueraDelHorario)
        {
            if (AlertaIntruso != null)
            {
                AlertaIntruso(this, new IntrusoEventArgs(nombreSensor, hora));
            }
        }
    }
}

class ServicioAlarma
{
    public void ActivarAlarma(object emisor, IntrusoEventArgs datos)
    {
        Console.WriteLine("Alarma activada: " + datos.NombreSensor + " abierto a las " + datos.HoraDeteccion);
    }
}

class ServicioRegistroIncidencias
{
    private List<string> incidencias = new List<string>();

    public void RegistrarIncidencia(object emisor, IntrusoEventArgs datos)
    {
        string incidencia = datos.NombreSensor + " - " + datos.HoraDeteccion;
        incidencias.Add(incidencia);
        Console.WriteLine("Incidencia guardada: " + incidencia);
    }
}

class EnergiaEventArgs : EventArgs
{
    public double ConsumoActual { get; set; }
    public double Umbral { get; set; }

    public EnergiaEventArgs(double consumoActual, double umbral)
    {
        ConsumoActual = consumoActual;
        Umbral = umbral;
    }
}

class MonitorEnergia
{
    public event EventHandler<EnergiaEventArgs> ConsumoExcesivoDetectado;

    public void ComprobarConsumo(double consumo, double umbral)
    {
        Console.WriteLine("Consumo registrado: " + consumo);

        if (consumo > umbral)
        {
            if (ConsumoExcesivoDetectado != null)
            {
                ConsumoExcesivoDetectado(this, new EnergiaEventArgs(consumo, umbral));
            }
        }
    }
}

class ServicioAjusteAutomatizado
{
    public void AjustarDispositivos(object emisor, EnergiaEventArgs datos)
    {
        Console.WriteLine("Ajuste automático: se reducirán los dispositivos para bajar el consumo.");
    }
}
