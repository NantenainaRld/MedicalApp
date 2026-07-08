using Microsoft.AspNetCore.Mvc;
using DinkToPdf;
using DinkToPdf.Contracts;
using MedicalApp.API.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace MedicalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PDFController : ControllerBase
    {
        private readonly IConverter _converter;
        private readonly IPatientService _patientService;
        private readonly IRendezVousService _rendezVousService;
        private readonly IOrdonnanceService _ordonnanceService;
        private readonly ILogger<PDFController> _logger;

        public PDFController(
            IConverter converter,
            IPatientService patientService,
            IRendezVousService rendezVousService,
            IOrdonnanceService ordonnanceService,
            ILogger<PDFController> logger)
        {
            _converter = converter;
            _patientService = patientService;
            _rendezVousService = rendezVousService;
            _ordonnanceService = ordonnanceService;
            _logger = logger;
        }

        [HttpGet("ordonnance/{id}")]
        public async Task<IActionResult> GenerateOrdonnancePDF(int id)
        {
            try
            {
                var ordonnance = await _ordonnanceService.GetOrdonnanceByIdAsync(id);
                
                var html = $@"
                <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; margin: 40px; }}
                            .header {{ text-align: center; margin-bottom: 30px; }}
                            .title {{ font-size: 24px; font-weight: bold; }}
                            .content {{ margin: 20px 0; }}
                            .medicament {{ margin: 10px 0; padding: 10px; border: 1px solid #ddd; }}
                            .footer {{ margin-top: 50px; text-align: center; font-size: 12px; color: #666; }}
                            table {{ width: 100%; border-collapse: collapse; }}
                            th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                            th {{ background-color: #f2f2f2; }}
                        </style>
                    </head>
                    <body>
                        <div class='header'>
                            <div class='title'>ORDONNANCE MÉDICALE</div>
                            <div>Date: {ordonnance.Date:dd/MM/yyyy}</div>
                        </div>
                        <div class='content'>
                            <p><strong>Patient:</strong> {ordonnance.PatientNom} {ordonnance.PatientPrenom}</p>
                            <p><strong>Médecin:</strong> Dr. {ordonnance.MedecinNom} {ordonnance.MedecinPrenom}</p>
                            <p><strong>Spécialité:</strong> {ordonnance.MedecinSpecialite}</p>
                        </div>
                        <div class='content'>
                            <h3>Médicaments prescrits</h3>
                            <table>
                                <tr>
                                    <th>Médicament</th>
                                    <th>Posologie</th>
                                    <th>Durée</th>
                                </tr>
                                <tr>
                                    <td>{ordonnance.Medicaments}</td>
                                    <td>{ordonnance.Posologie}</td>
                                    <td>{ordonnance.Duree}</td>
                                </tr>
                            </table>
                            <p><strong>Instructions:</strong> {ordonnance.Instructions}</p>
                        </div>
                        <div class='footer'>
                            <p>Cette ordonnance est valable jusqu'au {ordonnance.DateExpiration:dd/MM/yyyy}</p>
                            <p>Signature du médecin: _______________________</p>
                        </div>
                    </body>
                </html>";

                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 10 }
                };

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = null }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var pdfBytes = _converter.Convert(pdf);
                return File(pdfBytes, "application/pdf", $"ordonnance_{ordonnance.Id}_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la génération du PDF de l'ordonnance {id}");
                return StatusCode(500, "Erreur lors de la génération du PDF");
            }
        }

        [HttpGet("rendezvous/{id}")]
        public async Task<IActionResult> GenerateRendezVousPDF(int id)
        {
            try
            {
                var rendezVous = await _rendezVousService.GetRendezVousByIdAsync(id);
                
                var html = $@"
                <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; margin: 40px; }}
                            .header {{ text-align: center; margin-bottom: 30px; }}
                            .title {{ font-size: 24px; font-weight: bold; color: #1976d2; }}
                            .content {{ margin: 20px 0; }}
                            .info {{ margin: 10px 0; padding: 10px; background-color: #f5f5f5; }}
                            .footer {{ margin-top: 50px; text-align: center; font-size: 12px; color: #666; }}
                        </style>
                    </head>
                    <body>
                        <div class='header'>
                            <div class='title'>CONFIRMATION DE RENDEZ-VOUS</div>
                        </div>
                        <div class='content'>
                            <div class='info'>
                                <p><strong>Patient:</strong> {rendezVous.PatientNom} {rendezVous.PatientPrenom}</p>
                                <p><strong>Médecin:</strong> Dr. {rendezVous.MedecinNom} {rendezVous.MedecinPrenom}</p>
                                <p><strong>Date et heure:</strong> {rendezVous.DateHeure:dd/MM/yyyy HH:mm}</p>
                                <p><strong>Motif:</strong> {rendezVous.Motif}</p>
                                <p><strong>Statut:</strong> {rendezVous.Statut}</p>
                            </div>
                            <p><strong>Notes:</strong> {rendezVous.Notes ?? "Aucune note"}</p>
                        </div>
                        <div class='footer'>
                            <p>Ce document est une confirmation de rendez-vous médical.</p>
                            <p>Veuillez arriver 15 minutes avant l'heure prévue.</p>
                        </div>
                    </body>
                </html>";

                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4
                };

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8" }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var pdfBytes = _converter.Convert(pdf);
                return File(pdfBytes, "application/pdf", $"rendezvous_{rendezVous.Id}_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la génération du PDF du rendez-vous {id}");
                return StatusCode(500, "Erreur lors de la génération du PDF");
            }
        }
    }
}