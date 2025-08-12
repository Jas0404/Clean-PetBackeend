using CadastroPetAPI.Models;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CadastroPetAPI.Repositories
{
    public class PetRepository : IPetRepository
    {
        private readonly string _connectionString;

        public PetRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task CadastrarPetAsync(Pet pet)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"INSERT INTO castropet 
                (nome, especie, raca, idade, peso, tamanho, cor, pelo, observacoes, imagem, usuarioid)
                VALUES 
                (@nome, @especie, @raca, @idade, @peso, @tamanho, @cor, @pelo, @observacoes, @imagem, @usuarioid)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@nome", pet.Nome);
            command.Parameters.AddWithValue("@especie", pet.Especie);
            command.Parameters.AddWithValue("@raca", pet.Raca);
            command.Parameters.AddWithValue("@idade", pet.Idade);
            command.Parameters.AddWithValue("@peso", pet.Peso);
            command.Parameters.AddWithValue("@tamanho", pet.Tamanho);
            command.Parameters.AddWithValue("@cor", pet.Cor);
            command.Parameters.AddWithValue("@pelo", pet.Pelo);
            command.Parameters.AddWithValue("@observacoes", pet.Observacoes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@imagem", pet.Imagem ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@usuarioid", pet.UsuarioId);  // novo parâmetro

            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<Pet>> ObterPetsAsync()
        {
            var pets = new List<Pet>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"SELECT id, nome, especie, raca, idade, peso, tamanho, cor, pelo, observacoes, imagem, usuarioid 
                          FROM castropet";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var pet = new Pet
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Especie = reader.GetString("especie"),
                    Raca = reader.GetString("raca"),
                    Idade = reader.GetInt32("idade"),
                    Peso = reader.GetDecimal("peso"),
                    Tamanho = reader.GetString("tamanho"),
                    Cor = reader.GetString("cor"),
                    Pelo = reader.GetString("pelo"),
                    Observacoes = reader.IsDBNull(reader.GetOrdinal("observacoes")) ? null : reader.GetString("observacoes"),
                    Imagem = reader.IsDBNull(reader.GetOrdinal("imagem")) ? null : reader.GetString("imagem"),
                    UsuarioId = reader.GetString("usuarioid")
                };

                pets.Add(pet);
            }

            return pets;
        }

        public async Task<IEnumerable<Pet>> ObterPetsPorUsuarioAsync(string usuarioId)
        {
            var pets = new List<Pet>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"SELECT id, nome, especie, raca, idade, peso, tamanho, cor, pelo, observacoes, imagem, usuarioid
                          FROM castropet
                          WHERE usuarioid = @usuarioid";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@usuarioid", usuarioId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var pet = new Pet
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Especie = reader.GetString("especie"),
                    Raca = reader.GetString("raca"),
                    Idade = reader.GetInt32("idade"),
                    Peso = reader.GetDecimal("peso"),
                    Tamanho = reader.GetString("tamanho"),
                    Cor = reader.GetString("cor"),
                    Pelo = reader.GetString("pelo"),
                    Observacoes = reader.IsDBNull(reader.GetOrdinal("observacoes")) ? null : reader.GetString("observacoes"),
                    Imagem = reader.IsDBNull(reader.GetOrdinal("imagem")) ? null : reader.GetString("imagem"),
                    UsuarioId = reader.GetString("usuarioid")
                };

                pets.Add(pet);
            }

            return pets;
        }
    }
}
