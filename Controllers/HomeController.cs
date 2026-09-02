using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PartialViews.Models;

namespace PartialViews.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var servicos = new List<ServicoModel>
        {
            new ServicoModel
            {
                Id = 1,
                Nome = "Desenvolvimento Web",
                Descricao = "Criação de aplicações web modernas, responsivas e escaláveis com .NET.",
                Preco = 3500.00m,
                Disponivel = true
            },
            new ServicoModel
            {
                Id = 2,
                Nome = "Consultoria em Nuvem",
                Descricao = "Arquitetura, migração e otimização de infraestrutura em serviços de nuvem.",
                Preco = 2800.00m,
                Disponivel = true
            },
            new ServicoModel
            {
                Id = 3,
                Nome = "Auditoria de Segurança",
                Descricao = "Análise abrangente de vulnerabilidades e testes de segurança em sistemas.",
                Preco = 4200.00m,
                Disponivel = false
            }
        };

        return View(servicos);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}