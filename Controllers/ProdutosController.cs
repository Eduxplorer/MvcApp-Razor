// Importa as bibliotecas necessárias para o Controller funcionar.
using Microsoft.AspNetCore.Mvc;
using MvcApp.Data;
using MvcApp.Models;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Threading.Tasks; // Essencial para operações assíncronas como o upload de arquivos.

namespace MvcApp.Controllers
{
    // A classe ProdutosController herda de Controller, o que a torna apta a responder a requisições web.
    public class ProdutosController : Controller
    {
        // O repositório é usado para interagir com o banco de dados.
        private readonly ProdutoRepository _repo;
        // O IWebHostEnvironment é injetado para acessar informações do ambiente,
        // como o caminho da pasta wwwroot, onde salvaremos as imagens.
        private readonly IWebHostEnvironment _webHostEnvironment;

        // O construtor é o ponto de injeção de dependência.
        // O ASP.NET Core cria uma instância de IWebHostEnvironment e a fornece aqui.
        public ProdutosController(IWebHostEnvironment webHostEnvironment)
        {
            _repo = new ProdutoRepository();
            _webHostEnvironment = webHostEnvironment;
        }

        // Ação para listar todos os produtos. Responde a requisições GET para /Produtos/Index.
        public IActionResult Index()
        {
            var produtos = _repo.GetProdutos();
            return View(produtos);
        }

        // Ação para exibir os detalhes de um produto.
        public IActionResult Detalhes(int id)
        {
            var produto = _repo.GetProduto(id);
            if (produto == null)
                return NotFound();
            return View(produto);
        }

        // Ação para exibir o formulário de edição. Responde apenas a requisições GET.
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var produto = _repo.GetProduto(id);
            if (produto == null)
            {
                return NotFound();
            }
            return View(produto);
        }

        // Ação para processar os dados do formulário de edição. Responde apenas a requisições POST.
        // Recebe o objeto do produto e o arquivo da imagem, se houver.
        [HttpPost]
        public async Task<IActionResult> Editar(ProdutoModel produto, IFormFile? imagemFile)
        {
            if (ModelState.IsValid)
            {
                // Verifica se o usuário enviou um novo arquivo de imagem.
                if (imagemFile != null)
                {
                    // Constrói o caminho completo para a pasta 'images' dentro de 'wwwroot'.
                    string pastaDestino = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    
                    // Garante que a pasta existe. Se não, a cria.
                    if (!Directory.Exists(pastaDestino))
                    {
                        Directory.CreateDirectory(pastaDestino);
                    }
                    
                    // Cria um nome de arquivo único para evitar conflitos (ex: "guid_nomedaimagem.jpg").
                    string nomeArquivoUnico = Guid.NewGuid().ToString() + "_" + imagemFile.FileName;
                    string caminhoCompletoArquivo = Path.Combine(pastaDestino, nomeArquivoUnico);
                    
                    // Salva o novo arquivo no disco de forma assíncrona, melhorando a performance.
                    using (var fileStream = new FileStream(caminhoCompletoArquivo, FileMode.Create))
                    {
                        await imagemFile.CopyToAsync(fileStream);
                    }
                    
                    // Atualiza a propriedade do modelo com o nome do novo arquivo para salvar no banco.
                    produto.ImagemUrl = nomeArquivoUnico;
                }
                // Se nenhum arquivo foi enviado, a propriedade 'ImagemUrl' do modelo que chega aqui será nula.
                // O método de Update no repositório já está preparado para lidar com isso,
                // mantendo o valor original da imagem no banco de dados.
                
                bool sucesso = _repo.UpdateProduto(produto);
                if (sucesso)
                {
                    return RedirectToAction("Detalhes", new { id = produto.Id });
                }
                ModelState.AddModelError("", "Ocorreu um erro ao salvar as alterações.");
            }
            return View(produto);
        }

        // Ação para deletar um produto. Usa [HttpPost] e [ValidateAntiForgeryToken] para segurança.
        [HttpPost, ActionName("Deletar")]
        [ValidateAntiForgeryToken]
        public IActionResult Deletar(int id)
        {
            bool sucesso = _repo.DeleteProduto(id);

            if (sucesso)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        // Ação para exibir o formulário de criação. Responde a requisições GET.
        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        // Ação para processar os dados do formulário de criação. Responde a requisições POST.
        [HttpPost]
        public async Task<IActionResult> Criar(ProdutoModel produto, IFormFile? imagemFile)
        {
            if (ModelState.IsValid)
            {
                // Lógica de upload de imagem.
                if (imagemFile != null)
                {
                    string pastaDestino = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(pastaDestino))
                    {
                        Directory.CreateDirectory(pastaDestino);
                    }
                    string nomeArquivoUnico = Guid.NewGuid().ToString() + "_" + imagemFile.FileName;
                    string caminhoCompletoArquivo = Path.Combine(pastaDestino, nomeArquivoUnico);
                    using (var fileStream = new FileStream(caminhoCompletoArquivo, FileMode.Create))
                    {
                        await imagemFile.CopyToAsync(fileStream);
                    }
                    // Salva o nome do arquivo no modelo para ser persistido no banco de dados.
                    produto.ImagemUrl = nomeArquivoUnico;
                } else
                {
                    // Se nenhum arquivo for enviado, o Model Binding deixa o arquivo atual, ImagemUrl nulo.
                    // Deve buscar o valor antigo do banco para não perdê-lo
                    try
                    {
                        var produtoOriginal = _repo.GetProduto(produto.Id);
                        if (produtoOriginal != null)
                        {
                            // Seta a ImagemUrl do objeto 'produto' (veio do formulário 'form') para ser igual a ImagemURL do banco 'produtoOriginal'
                            produto.ImagemUrl = produtoOriginal.ImagemUrl;
                        }
                    } catch(Exception)
                    {
                        // Em um app real, logariamos este erro para acompanhamento
                        // Se falhar a ImagemURL ficará nula.
                    }
                }
                
                bool sucesso = _repo.CreateProduto(produto);
                if (sucesso)
                {
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Ocorreu um erro ao salvar o novo produto.");
            }
            return View(produto);
        }
    }
}