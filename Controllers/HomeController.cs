using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {

        Cliente cliente1 = new Cliente(1, "Emanuela", "111.111.111/50", "manussol@email.com", "Madruga");
        Cliente cliente2 = new Cliente(2, "Alex", "222.111.111/50", "Alexxx@email.com", "Pro");
        Cliente cliente3 = new Cliente(3, "Yaya", "333.111.111/50", "YayaCar@email.com", "Chuchuca");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);

        ViewBag.listaClientes = listaClientes;

        Fornecedor fornecedor1 = new Fornecedor(1, "Senai Pet", "000.111.2222/0001-01", "senaipet@gmail.com");
        Fornecedor fornecedor2 = new Fornecedor(2, "Lulu Pet", "111.111.3333/0001-10", "lulupet@gmail.com");

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);

        ViewBag.listaFornecedores = listaFornecedores;


        return View();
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
