using Microsoft.EntityFrameworkCore;
using Pubs.Api.DTOs;
using Pubs.Api.Models;
using Pubs.API.Data;
using Pubs.API.Interfaces;

namespace Pubs.API.Services
{
    public class TitleService(PubsContext context) : ITitleService
    {
        private readonly PubsContext _context = context;

        public async Task<IEnumerable<TitleDto>> GetAllTitlesAsync()
        {
            return await _context.Titles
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

        public async Task<TitleDto> GetTitleByIdAsync(string id)
        {
            var title = await _context.Titles
                .Include(t => t.Publisher)
                .FirstOrDefaultAsync(t => t.TitleId == id);

            return title == null
                ? throw new ArgumentException("Título não encontrado")
                : new TitleDto
            {
                TitleId = title.TitleId,
                TitleName = title.TitleName,
                Type = title.Type,
                PubId = title.PubId ?? string.Empty,
                Price = title.Price,
                Advance = title.Advance,
                Royalty = title.Royalty,
                YtdSales = title.YtdSales,
                Notes = title.Notes ?? string.Empty,
                PubDate = title.PubDate,
                PublisherName = title.Publisher != null ? title.Publisher.PubName ?? "N/A" : "N/A"
            };
        }

        public async Task<TitleDto> CreateTitleAsync(CreateTitleDto titleDto)
        {
            // VALIDAÇÃO: Verificar se já existe um título com o mesmo ID
            var existingTitle = await _context.Titles
                .FirstOrDefaultAsync(t => t.TitleId == titleDto.TitleId);

            if (existingTitle != null)
                throw new ArgumentException($"Já existe um título com o ID: {titleDto.TitleId}");

            // VALIDAÇÃO: Verificar se o publisher existe (se PubId foi fornecido)
            if (!string.IsNullOrEmpty(titleDto.PubId))
            {
                var publisherExists = await _context.Publishers
                    .AnyAsync(p => p.PubId == titleDto.PubId);

                if (!publisherExists)
                    throw new ArgumentException($"Publisher com ID {titleDto.PubId} não encontrado");
            }

            var title = new Title
            {
                TitleId = titleDto.TitleId,
                TitleName = titleDto.TitleName,
                Type = titleDto.Type,
                PubId = titleDto.PubId,
                Price = titleDto.Price,
                Advance = titleDto.Advance,
                Royalty = titleDto.Royalty,
                Notes = titleDto.Notes,
                PubDate = DateTime.Now
            };

            _context.Titles.Add(title);
            await _context.SaveChangesAsync();

            return await GetTitleByIdAsync(title.TitleId);
        }

        public async Task UpdateTitleAsync(string id, CreateTitleDto titleDto)
        {
            var title = await _context.Titles.FindAsync(id) ?? throw new ArgumentException("Título não encontrado");

            // VALIDAÇÃO: Verificar se o publisher existe (se PubId foi fornecido)
            if (!string.IsNullOrEmpty(titleDto.PubId))
            {
                var publisherExists = await _context.Publishers
                    .AnyAsync(p => p.PubId == titleDto.PubId);

                if (!publisherExists)
                    throw new ArgumentException($"Publisher com ID {titleDto.PubId} não encontrado");
            }

            title.TitleName = titleDto.TitleName;
            title.Type = titleDto.Type;
            title.PubId = titleDto.PubId;
            title.Price = titleDto.Price;
            title.Advance = titleDto.Advance;
            title.Royalty = titleDto.Royalty;
            title.Notes = titleDto.Notes;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteTitleAsync(string id)
        {
            var title = await _context.Titles
                .Include(t => t.Sales)
                .FirstOrDefaultAsync(t => t.TitleId == id) ?? throw new ArgumentException("Título não encontrado");

            // VALIDAÇÃO: Não permitir deletar título com vendas associadas
            if (title.Sales.Count != 0)
                throw new InvalidOperationException("Não é possível deletar um título que possui vendas associadas.");

            _context.Titles.Remove(title);
            await _context.SaveChangesAsync();
        }

        // MÉTODO PARA SALVAR ALTERAÇÕES EXPLÍCITAS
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
    }
}