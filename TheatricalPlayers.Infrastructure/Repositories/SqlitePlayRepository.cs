using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Infrastructure.Data;

namespace TheatricalPlayers.Infrastructure.Repositories;

public class SqlitePlayRepository : IPlayRepository
{
    private readonly AppDbContext _context;

    public SqlitePlayRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Play>> GetAllAsync()
    {
        return await _context.Plays.ToListAsync();
    }

    public async Task<Play?> GetByIdAsync(string id)
    {
        return await _context.Plays
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Play?> GetByNameAsync(string name)
    {
        return await _context.Plays
            .FirstOrDefaultAsync(x => x.Name == name);
    }

    public async Task AddAsync(Play play)
    {
        play.Id = GenerateId(play.Name);

        _context.Plays.Add(play);

        await _context.SaveChangesAsync();
    }

    private static string GenerateId(string name)
    {
        // Remove acentos
        var normalized = name.Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder();

        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(c);
            }
        }

        var id = builder.ToString();

        // minúsculo
        id = id.ToLowerInvariant();
        // espaços -> hífen
        id = Regex.Replace(id, @"\s+", "-");
        // remove caracteres especiais
        id = Regex.Replace(id, @"[^a-z0-9\-]", "");
        // remove hífens duplicados
        id = Regex.Replace(id, @"\-{2,}", "-");

        return id.Trim('-');
    }

    public async Task<IReadOnlyCollection<Play>> listParts()
    {
        return await _context.Plays
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}