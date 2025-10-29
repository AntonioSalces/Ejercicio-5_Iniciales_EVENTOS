using System;
using System.Threading;

namespace Coding.Exercise
{
    public class Exercise
    {
        public class Transaccion
        {
            public int identificador { get; set; }
            public string fechaTransaccion { get; set; }
        }

        public class TransaccionEventArgs : EventArgs
        {
            public Transaccion transaccion { get; set; }
        }

        public class PasarelaDePago
        {
            public event EventHandler<TransaccionEventArgs> TransaccionFinalizada;

            protected virtual void EnTransaccionFinalizada(Transaccion transaccion_)
            {
                if (TransaccionFinalizada != null)
                    TransaccionFinalizada(this, new TransaccionEventArgs() { transaccion = transaccion_ });
            }

            public void Pago(Transaccion transaccion_)
            {
                Console.WriteLine("Procesando pago...");
                Thread.Sleep(2000);
                EnTransaccionFinalizada(transaccion_);
            }
        }
    }

    public class GestorEmail
    {
        public void EnviarEmail(object sender, Coding.Exercise.Exercise.TransaccionEventArgs e)
        {
            Console.WriteLine("Se ha creado un email con la factura de pago.");
        }
    }

    public class GestorDeFacturacion
    {
        public void EmitirFactura(object sender, Coding.Exercise.Exercise.TransaccionEventArgs e)
        {
            // Utiliza los datos recibidos de la transacción para mostrar el mensaje pedido
            Console.WriteLine("La factura correspondiente a la transacción " + e.transaccion.identificador + " fue emitida con fecha " + e.transaccion.fechaTransaccion + ".");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var pasarela = new Coding.Exercise.Exercise.PasarelaDePago();
            var gestorEmail = new GestorEmail();
            var gestorFactura = new GestorDeFacturacion();

            // Suscribimos ambos métodos al evento de fin de transacción
            pasarela.TransaccionFinalizada += gestorEmail.EnviarEmail;
            pasarela.TransaccionFinalizada += gestorFactura.EmitirFactura;

            var transaccion = new Coding.Exercise.Exercise.Transaccion
            {
                identificador = 71645331,
                fechaTransaccion = "30/06/2010"
            };
            pasarela.Pago(transaccion);
        }
    }
}
