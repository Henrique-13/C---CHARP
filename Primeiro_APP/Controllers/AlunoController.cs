using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Primeiro_APP.Controllers
{
    public class AlunoController : Controller
    {

        [ViewData] public string nome { get; set; }

        [ViewData] public string sobrenome { get; set; }


        public IActionResult Index()
        {

            ViewBag.nota = "Aluno nota 10";
            ViewData["Escola"] = "Escola Pedro Fonseca";

            nome = "Henrique";
            sobrenome = "Buriti";



            return View();
        }
        public IActionResult teste()
        {
            TempData["MSG_EX"] = "Mensagem do TempData";
            return RedirectToAction("Resultado");
        }
            public IActionResult Resultado()
            {
            if (TempData["MEG_EX"] != null)

                ViewBag.Exmplo = "Aluno do 3B";

                return View();


            }
          
        }
    }

