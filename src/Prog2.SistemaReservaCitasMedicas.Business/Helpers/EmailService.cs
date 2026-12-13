using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace Prog2.SistemaReservaCitasMedicas.Business.Helpers
{
    public class EmailService
    {
        public void EnviarConfirmacionCita(
            string correoDestino,
            string nombrePaciente,
            string nombreServicio,
            DateTime fechaHora)
        {
            EnviarNotificacionCita(
                correoDestino,
                nombrePaciente,
                nombreServicio,
                fechaHora,
                "confirmada");
        }

        public void EnviarNotificacionCita(
            string correoDestino,
            string nombrePaciente,
            string nombreServicio,
            DateTime fechaHora,
            string estadoCita)
        {
            string host = ConfigurationManager.AppSettings["SmtpHost"];
            string remitente = ConfigurationManager.AppSettings["SmtpUser"];
            string clave = ConfigurationManager.AppSettings["SmtpPass"];
            string puertoTexto = ConfigurationManager.AppSettings["SmtpPort"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(remitente) ||
                string.IsNullOrWhiteSpace(clave) ||
                string.IsNullOrWhiteSpace(correoDestino))
            {
                return;
            }

            int puerto = int.TryParse(puertoTexto, out int p) ? p : 587;

            string asunto = "Notificación de Cita Médica";
            if (estadoCita == "confirmada")
                asunto = "Confirmación de Cita Médica";
            else if (estadoCita == "reprogramada")
                asunto = "Reprogramación de Cita Médica";
            else if (estadoCita == "cancelada")
                asunto = "Cancelación de Cita Médica";

            using (var mensaje = new MailMessage())
            {
                mensaje.From = new MailAddress(
                    remitente, "Clínica Santana Pérez");
                mensaje.To.Add(correoDestino);
                mensaje.Subject = asunto;
                mensaje.Body =
                    $"Hola {nombrePaciente},\n\n" +
                    $"Le informamos que su cita médica ha sido {estadoCita} con los siguientes datos:\n" +
                    $"- Servicio: {nombreServicio}\n" +
                    $"- Fecha y hora: {fechaHora:dd/MM/yyyy hh:mm tt}\n\n" +
                    $"Gracias por preferirnos.";

                using (var cliente = new SmtpClient(host, puerto))
                {
                    cliente.EnableSsl = true;
                    cliente.Credentials =
                        new NetworkCredential(remitente, clave);
                    cliente.Send(mensaje);
                }
            }
        }
    }
}