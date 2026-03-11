using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Primeiro_APP.Controllers
{
    public class ProfessorController : Controller
    {

        [ViewData] public string nome { get; set; }

        [ViewData] public string sobrenome { get; set; }


        public IActionResult Index()
        {

            ViewBag.nho = "10";
            ViewData["Materia"] = "Portugues - Matematica - Projeto de vida - Historia";
            ViewData["Escola"] = "Escola Pedro Fonseca";
            
            nome = "Eric";
            sobrenome = "Jose";



            return View();
        }
        public IActionResult informacao()
        {
            TempData["MSG_EX"] = "Mensagem do TempData";
            return RedirectToAction("Informaçoes Prof");
        }
        public IActionResult Materia()
        {
            if (TempData["MEG_EX"] != null)

                ViewBag.Exmplo = "Portugues";

            return View();


        }
        
        public IActionResult RedirecionamentoRoute()
        {
            return RedirectToRoute(new { Controller = "Professor", Action = "Informações" });
        }
    }
}
