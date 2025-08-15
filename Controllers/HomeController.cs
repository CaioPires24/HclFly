using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DroneCaio.Models;

namespace DroneCaio.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Dados para a página inicial
        var services = new List<ServiceModel>
        {
            new ServiceModel
            {
                Title = "Filmagem Aérea",
                Description = "Capturas cinematográficas profissionais com qualidade 4K",
                Icon = "video",
                Features = new List<string> { "Qualidade 4K", "Estabilização profissional", "Edição incluída" }
            },
            new ServiceModel
            {
                Title = "Fotografia Aérea",
                Description = "Imagens aéreas de alta resolução para diversos projetos",
                Icon = "camera",
                Features = new List<string> { "Alta resolução", "Múltiplos ângulos", "Tratamento profissional" }
            },
            new ServiceModel
            {
                Title = "Inspeção Técnica",
                Description = "Inspeções seguras e precisas com tecnologia avançada",
                Icon = "search",
                Features = new List<string> { "Relatórios detalhados", "Segurança garantida", "Análise técnica" }
            }
        };

        var portfolioItems = new List<PortfolioItemModel>
        {
            new PortfolioItemModel
            {
                Title = "Vista Aérea da Cidade",
                Description = "Filmagem aérea urbana ao pôr do sol",
                ImageUrl = "/images/cidade_por_do_sol.jpg",
                Category = "Urbano",
                Date = DateTime.Now.AddDays(-30),
                Location = "Centro da Cidade"
            },
            new PortfolioItemModel
            {
                Title = "Paisagem Natural",
                Description = "Fotografia aérea de paisagem montanhosa",
                ImageUrl = "/images/paisagem_montanha.jpg",
                Category = "Natureza",
                Date = DateTime.Now.AddDays(-15),
                Location = "Serra da Mantiqueira"
            },
            new PortfolioItemModel
            {
                Title = "Rio Serpenteante",
                Description = "Vista aérea de rio em meio à vegetação",
                ImageUrl = "/images/paisagem_rio.jpg",
                Category = "Natureza",
                Date = DateTime.Now.AddDays(-7),
                Location = "Vale do Paraíba"
            }
        };

        ViewBag.Services = services;
        ViewBag.PortfolioItems = portfolioItems;

        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Services()
    {
        var services = new List<ServiceModel>
        {
            new ServiceModel
            {
                Title = "Filmagem Aérea Profissional",
                Description = "Capturas cinematográficas de alta qualidade para eventos, casamentos e projetos corporativos",
                Icon = "video",
                Features = new List<string> 
                { 
                    "Qualidade 4K Ultra HD", 
                    "Estabilização gimbal 3 eixos", 
                    "Edição profissional incluída",
                    "Entrega em múltiplos formatos"
                }
            },
            new ServiceModel
            {
                Title = "Fotografia Aérea",
                Description = "Imagens aéreas de alta resolução para imóveis, arquitetura e paisagens",
                Icon = "camera",
                Features = new List<string> 
                { 
                    "Resolução até 20MP", 
                    "Múltiplos ângulos e perspectivas", 
                    "Tratamento e edição profissional",
                    "Entrega em alta resolução"
                }
            },
            new ServiceModel
            {
                Title = "Inspeção Técnica",
                Description = "Inspeções seguras de telhados, fachadas e estruturas com relatórios detalhados",
                Icon = "search",
                Features = new List<string> 
                { 
                    "Relatórios técnicos detalhados", 
                    "Segurança total na operação", 
                    "Análise termográfica disponível",
                    "Documentação fotográfica completa"
                }
            },
            new ServiceModel
            {
                Title = "Mapeamento Aéreo",
                Description = "Levantamentos topográficos e mapeamento de áreas com precisão",
                Icon = "map",
                Features = new List<string> 
                { 
                    "Precisão centimétrica", 
                    "Modelos 3D detalhados", 
                    "Ortomosaicos georreferenciados",
                    "Relatórios técnicos especializados"
                }
            },
            new ServiceModel
            {
                Title = "Tour Virtual 360°",
                Description = "Experiências imersivas para imóveis e estabelecimentos comerciais",
                Icon = "globe",
                Features = new List<string> 
                { 
                    "Visualização 360° completa", 
                    "Interface interativa", 
                    "Compatível com VR",
                    "Integração com websites"
                }
            },
            new ServiceModel
            {
                Title = "Monitoramento de Obras",
                Description = "Acompanhamento do progresso de construções com relatórios periódicos",
                Icon = "trending-up",
                Features = new List<string> 
                { 
                    "Relatórios periódicos", 
                    "Comparativo temporal", 
                    "Documentação completa",
                    "Acesso online aos dados"
                }
            }
        };

        return View(services);
    }

    public IActionResult Portfolio()
    {
        var portfolioItems = new List<PortfolioItemModel>
        {
            new PortfolioItemModel
            {
                Title = "Vista Aérea da Cidade",
                Description = "Filmagem aérea urbana capturada durante o pôr do sol, destacando a arquitetura moderna e o movimento da cidade",
                ImageUrl = "/images/cidade_por_do_sol.jpg",
                Category = "Urbano",
                Date = DateTime.Now.AddDays(-30),
                Location = "Centro da Cidade"
            },
            new PortfolioItemModel
            {
                Title = "Paisagem Montanhosa",
                Description = "Fotografia aérea de paisagem natural, mostrando a beleza das montanhas e vales",
                ImageUrl = "/images/paisagem_montanha.jpg",
                Category = "Natureza",
                Date = DateTime.Now.AddDays(-15),
                Location = "Serra da Mantiqueira"
            },
            new PortfolioItemModel
            {
                Title = "Rio Serpenteante",
                Description = "Vista aérea única de rio em meio à vegetação exuberante, capturando a harmonia da natureza",
                ImageUrl = "/images/paisagem_rio.jpg",
                Category = "Natureza",
                Date = DateTime.Now.AddDays(-7),
                Location = "Vale do Paraíba"
            },
            new PortfolioItemModel
            {
                Title = "Composição Abstrata",
                Description = "Fotografia aérea artística explorando formas e texturas naturais de uma perspectiva única",
                ImageUrl = "/images/paisagem_abstrata.jpg",
                Category = "Arte",
                Date = DateTime.Now.AddDays(-5),
                Location = "Região Costeira"
            }
        };

        return View(portfolioItems);
    }

    public IActionResult Contact()
    {
        return View(new ContactModel());
    }

    [HttpPost]
    public IActionResult Contact(ContactModel model)
    {
        if (ModelState.IsValid)
        {
            // Aqui seria implementado o envio do email
            TempData["Success"] = "Mensagem enviada com sucesso! Entraremos em contato em breve.";
            return RedirectToAction("Contact");
        }

        return View(model);
    }

    public IActionResult Quote()
    {
        return View(new QuoteModel());
    }

    [HttpPost]
    public IActionResult Quote(QuoteModel model)
    {
        if (ModelState.IsValid)
        {
            // Aqui seria implementado o envio do orçamento
            TempData["Success"] = "Solicitação de orçamento enviada com sucesso! Entraremos em contato em até 24 horas.";
            return RedirectToAction("Quote");
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
