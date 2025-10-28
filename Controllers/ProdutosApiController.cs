using Microsoft.AspNetCore.Mvc;
using MvcApp.Data;
using MvcApp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http; // Necessário para IFormFile
using System.IO;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

// Define que esta classe é um Controller de API e a rota base.
[ApiController]
[Route("api/produtos")]
public class ProdutosApiController : ControllerBase
{
    // O repositório encapsula a lógica de acesso a dados (CRUD com ADO.NET).
    private readonly ProdutoRepository _repo;
    
    // Usado para acessar informações do ambiente web, como o caminho da pasta wwwroot.
    private readonly IWebHostEnvironment _webHostEnvironment;

    // Construtor: Injeção de Dependência para IWebHostEnvironment.
    public ProdutosApiController(IWebHostEnvironment webHostEnvironment)
    {
        _repo = new ProdutoRepository();
        _webHostEnvironment = webHostEnvironment;
    }

    // Ação para LER todos os produtos (GET /api/produtos)
    [HttpGet]
    public ActionResult<IEnumerable<ProdutoModel>> Get()
    {
        var produtos = _repo.GetProdutos();
        return Ok(produtos);
    }

    // Ação para LER um produto específico (GET /api/produtos/5)
    [HttpGet("{id}")]
    public ActionResult<ProdutoModel> Get(int id)
    {
        var produto = _repo.GetProduto(id);
        if (produto == null)
        {
            return NotFound();
        }
        return Ok(produto);
    }

    // Ação para CRIAR um novo produto (POST /api/produtos)
    // [FromForm] indica que o payload virá como multipart/form-data.
    public async Task<ActionResult> Post([FromForm] ProdutoModel produto, IFormFile? imagemFile)
    {
        // Validação básica
        if (string.IsNullOrEmpty(produto.Nome) || produto.Preco <= 0)
        {
             return BadRequest("Dados inválidos: Nome e Preço são obrigatórios.");
        }
        
        // 1. Processa o upload do arquivo
        if (imagemFile != null)
        {
            // Salva o arquivo e obtém o nome único gerado
            produto.ImagemUrl = await SaveFile(imagemFile);
        }
        
        produto.Id = 0; // Garante que o ID será gerado pelo banco na criação

        // 2. Persiste os dados (com o ImagemUrl ou null)
        bool sucesso = _repo.CreateProduto(produto);

        if (sucesso)
        {
            // Retorna 201 Created para indicar sucesso na criação
            return StatusCode(201, new { Message = "Produto criado com sucesso!" });
        }

        return StatusCode(500, "Erro ao criar o produto no banco de dados.");
    }

    // Ação para ATUALIZAR um produto (PUT /api/produtos/5)
    [HttpPut("{id}")]
    public async Task<ActionResult> Put(int id, [FromForm] ProdutoModel produto, IFormFile? imagemFile)
    {
        if (id != produto.Id)
        {
            return BadRequest("O ID da rota não coincide com o ID do objeto.");
        }
        
        if (string.IsNullOrEmpty(produto.Nome) || produto.Preco <= 0)
        {
             return BadRequest("Dados inválidos: Nome e Preço são obrigatórios.");
        }

        // 1. Busca o produto existente para obter a ImagemUrl antiga (se não houver novo upload)
        var produtoExistente = _repo.GetProduto(id);
        if (produtoExistente == null)
        {
            return NotFound("Produto não encontrado para atualização.");
        }

        // 2. Processa o novo upload, se houver.
        if (imagemFile != null)
        {
            // Salva o novo arquivo e atualiza a URL
            produto.ImagemUrl = await SaveFile(imagemFile);
        }
        else if (string.IsNullOrEmpty(produto.ImagemUrl))
        {
            // Caso o front-end tenha enviado o campo de arquivo vazio, mas queira manter a imagem
            // (a lógica de exclusão de arquivo é mais complexa e omitida aqui, mas a URL é mantida)
            produto.ImagemUrl = produtoExistente.ImagemUrl; 
        }

        // 3. Persiste a atualização
        bool sucesso = _repo.UpdateProduto(produto);

        if (sucesso)
        {
            // Retorna 204 No Content para indicar sucesso na atualização
            return NoContent();
        }
        
        return StatusCode(500, "Erro ao atualizar o produto no banco de dados.");
    }

    // Ação para DELETAR um produto (DELETE /api/produtos/5)
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        // (Nota: Em um projeto completo, a imagem no disco também deveria ser deletada aqui.)
        
        if (_repo.GetProduto(id) == null)
        {
            return NotFound("Produto não encontrado para exclusão.");
        }
        
        bool sucesso = _repo.DeleteProduto(id);

        if (sucesso)
        {
            return NoContent();
        }

        return StatusCode(500, "Erro ao deletar o produto no banco de dados.");
    }
    
    // Método auxiliar para salvar o arquivo no disco (pasta wwwroot/images).
    private async Task<string> SaveFile(IFormFile file)
    {
        // Define o caminho para a pasta "images" dentro de wwwroot
        string pastaDestino = Path.Combine(_webHostEnvironment.WebRootPath, "images");
        if (!Directory.Exists(pastaDestino))
        {
            Directory.CreateDirectory(pastaDestino);
        }
        
        // Cria um nome de arquivo único (GUID + Nome Original)
        string nomeArquivoUnico = Guid.NewGuid().ToString() + "_" + file.FileName;
        string caminhoCompletoArquivo = Path.Combine(pastaDestino, nomeArquivoUnico);
        
        // Salva o arquivo no sistema de arquivos do servidor
        using (var fileStream = new FileStream(caminhoCompletoArquivo, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }
        
        // Retorna o nome do arquivo para ser salvo no banco de dados
        return nomeArquivoUnico;
    }
}