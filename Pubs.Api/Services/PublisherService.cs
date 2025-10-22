// Services/PublisherService.cs - CORRIGIDO
using Microsoft.EntityFrameworkCore;
using Pubs.Api.DTOs;
using Pubs.Api.Models;
using Pubs.API.Data;
using Pubs.API.Interfaces;

namespace Pubs.API.Services
{
    public class PublisherService(PubsContext context) : IPublisherService
    {
        private readonly PubsContext _context = context;

        public async Task<IEnumerable<PublisherDto>> GetAllPublishersAsync()
        {
            return await _context.Publishers
                .Include(p => p.Titles)
                .Select(p => new PublisherDto
                {
                    PubId = p.PubId,
                    PubName = p.PubName ?? "N/A",
                    City = p.City ?? "N/A",
                    State = p.State ?? "N/A",
                    Country = p.Country ?? "N/A",
                    TitlesCount = p.Titles.Count
                })
                .ToListAsync();
        }

        public async Task<PublisherDto> GetPublisherByIdAsync(string id)
        {
            var publisher = await _context.Publishers
                .Include(p => p.Titles)
                .FirstOrDefaultAsync(p => p.PubId == id) ?? throw new ArgumentException("Publicação não encontrada");
            return new PublisherDto
            {
                PubId = publisher.PubId,
                PubName = publisher.PubName ?? "N/A",
                City = publisher.City ?? "N/A",
                State = publisher.State ?? "N/A",
                Country = publisher.Country ?? "N/A",
                TitlesCount = publisher.Titles.Count
            };
        }

        public async Task<PublisherDto> CreatePublisherAsync(CreatePublisherDto publisherDto)
        {
            //CONVERTER PARA MAIÚSCULAS
            publisherDto.PubId = publisherDto.PubId.ToUpper();

            //VALIDAÇÃO CONFORME CONSTRAINT DO BANCO
            if (!IsValidPubId(publisherDto.PubId))
            {
                throw new ArgumentException(
                    "PubId inválido. Valores permitidos: " +
                    "'1756', '1622', '0877', '0736', '1389' " +
                    "ou qualquer código que comece com '99' seguido de dois dígitos (ex: '9900', '9952')");
            }

            //VERIFICAR SE JÁ EXISTE
            var existingPublisher = await _context.Publishers
                .FirstOrDefaultAsync(p => p.PubId == publisherDto.PubId);

            if (existingPublisher != null)
            {
                throw new ArgumentException($"Já existe um publisher com o ID: {publisherDto.PubId}. " +
                                          $"Publisher existente: {existingPublisher.PubName}");
            }

            var publisher = new Publisher
            {
                PubId = publisherDto.PubId,
                PubName = publisherDto.PubName,
                City = publisherDto.City,
                State = publisherDto.State,
                Country = publisherDto.Country
            };

            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();

            return new PublisherDto
            {
                PubId = publisher.PubId,
                PubName = publisher.PubName,
                City = publisher.City,
                State = publisher.State,
                Country = publisher.Country,
                TitlesCount = 0
            };
        }

        public async Task UpdatePublisherAsync(string id, UpdatePublisherDto publisherDto)
        {
            var publisher = await _context.Publishers.FindAsync(id) ?? throw new ArgumentException("Publicação não encontrada");
            publisher.PubName = publisherDto.PubName;
            publisher.City = publisherDto.City;
            publisher.State = publisherDto.State;
            publisher.Country = publisherDto.Country;

            await _context.SaveChangesAsync();
        }

        public async Task DeletePublisherAsync(string id)
        {
            var publisher = await _context.Publishers
                .Include(p => p.Titles)
                .FirstOrDefaultAsync(p => p.PubId == id) ?? throw new ArgumentException("Publicação não encontrada");
            if (publisher.Titles.Count != 0)
                throw new InvalidOperationException("Não é possível deletar um publisher que possui títulos associados.");

            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TitleDto>> GetPublisherTitlesAsync(string publisherId)
        {
            var publisherExists = await _context.Publishers
                .AnyAsync(p => p.PubId == publisherId);

            if (!publisherExists)
                throw new ArgumentException("Publicação não encontrada");

            return await _context.Titles
                .Where(t => t.PubId == publisherId)
                .Include(t => t.Publisher)
                .Select(t => new TitleDto
                {
                    TitleId = t.TitleId,
                    TitleName = t.TitleName,
                    Type = t.Type,
                    PubId = t.PubId ?? string.Empty,
                    Price = t.Price,
                    Advance = t.Advance,
                    Royalty = t.Royalty,
                    YtdSales = t.YtdSales,
                    Notes = t.Notes ?? string.Empty,
                    PubDate = t.PubDate,
                    PublisherName = t.Publisher != null ? t.Publisher.PubName ?? "N/A" : "N/A"
                })
                .ToListAsync();
        }

        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar alterações: {ex.Message}");
                return false;
            }
        }

        // VALIDAÇÃO EXATA DA CONSTRAINT DO BANCO
        private static bool IsValidPubId(string pubId)
        {
            if (string.IsNullOrWhiteSpace(pubId) || pubId.Length != 4)
                return false;

            // Valores fixos permitidos
            var allowedIds = new[] { "1756", "1622", "0877", "0736", "1389" };
            if (allowedIds.Contains(pubId))
                return true;

            // Padrão: começa com "99" e depois dois dígitos (9900-9999)
            if (pubId.StartsWith("99") &&
                char.IsDigit(pubId[2]) &&
                char.IsDigit(pubId[3]))
                return true;

            return false;
        }

        // MÉTODO PARA OBTER PUB_IDS DISPONÍVEIS
        public async Task<List<string>> GetAvailablePubIdsAsync()
        {
            var allPossibleIds = new List<string>();

            // Adicionar os valores fixos
            var fixedIds = new[] { "1756", "1622", "0877", "0736", "1389" };
            allPossibleIds.AddRange(fixedIds);

            // Adicionar todos os padrões 99XX
            for (int i = 0; i <= 99; i++)
            {
                allPossibleIds.Add($"99{i:D2}");
            }

            // Obter os IDs já em uso
            var usedIds = await _context.Publishers
                .Select(p => p.PubId)
                .ToListAsync();

            // Retornar apenas os disponíveis
            return allPossibleIds.Except(usedIds).ToList();
        }
    }
}