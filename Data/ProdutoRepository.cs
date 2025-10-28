using Microsoft.Data.SqlClient;
using MvcApp.Models;
using System.Collections.Generic;

namespace MvcApp.Data
{
    public class ProdutoRepository
    {
        private string connectionString = "Server = TIT0577568W11-1\\SQLEXPRESS;Database = LojaMvc;TrustServerCertificate=True;Trusted_Connection=true;MultipleActiveResultSets=true;";
// MultipleActiveResultSets=true
        public List<ProdutoModel> GetProdutos()
        {
            var produtos = new List<ProdutoModel>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // O campo 'ImagemUrl' foi adicionado à instrução SELECT.
                var command = new SqlCommand("SELECT Id, Nome, Preco, Descricao, ImagemUrl FROM Produtos", connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produtos.Add(new ProdutoModel
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Preco = reader.GetDecimal(2),
                            Descricao = reader.GetString(3),
                            // O campo `ImagemUrl` é lido, tratando a possibilidade de ser nulo no banco.
                            ImagemUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
                        });
                    }
                }
            }
            return produtos;
        }

        public ProdutoModel GetProduto(int id)
        {
            ProdutoModel produto = null;

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // O campo 'ImagemUrl' foi adicionado à instrução SELECT.
                var command = new SqlCommand("SELECT Id, Nome, Preco, Descricao, ImagemUrl FROM Produtos WHERE Id = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                                                                                                            
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        produto = new ProdutoModel
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Preco = reader.GetDecimal(2),
                            Descricao = reader.GetString(3),
                            // O campo `ImagemUrl` é lido, tratando a possibilidade de ser nulo no banco.
                            ImagemUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
                        };
                    }
                }
            }
            return produto;
        }
        
        public bool UpdateProduto(ProdutoModel produto)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // A instrução SQL de UPDATE foi modificada para incluir a coluna 'ImagemUrl'.
                    string sql = "UPDATE Produtos SET Nome = @Nome, Preco = @Preco, Descricao = @Descricao, ImagemUrl = @ImagemUrl WHERE Id = @Id";
                    var command = new SqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@Nome", produto.Nome);
                    command.Parameters.AddWithValue("@Preco", produto.Preco);
                    command.Parameters.AddWithValue("@Descricao", produto.Descricao);
                    command.Parameters.AddWithValue("@ImagemUrl", produto.ImagemUrl ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Id", produto.Id);

                    int linhasAfetadas = command.ExecuteNonQuery();

                    return linhasAfetadas > 0;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
        
        public bool DeleteProduto(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string sql = "DELETE FROM Produtos WHERE Id = @Id";
                    var command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@Id", id);

                    int linhasAfetadas = command.ExecuteNonQuery();

                    return linhasAfetadas > 0;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public bool CreateProduto(ProdutoModel produto)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // A instrução SQL de INSERT foi modificada para incluir a coluna 'ImagemUrl'.
                    string sql = "INSERT INTO Produtos (Nome, Preco, Descricao, ImagemUrl) VALUES (@Nome, @Preco, @Descricao, @ImagemUrl)";
                    var command = new SqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@Nome", produto.Nome ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Preco", produto.Preco);
                    command.Parameters.AddWithValue("@Descricao", produto.Descricao ?? (object)DBNull.Value);
                    // Adiciona o novo parâmetro para a URL da imagem.
                    command.Parameters.AddWithValue("@ImagemUrl", produto.ImagemUrl ?? (object)DBNull.Value);

                    int linhasAfetadas = command.ExecuteNonQuery();

                    return linhasAfetadas > 0;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
    }
}