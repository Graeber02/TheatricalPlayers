using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Enums;

namespace TheatricalPlayers.Domain.Interfaces;

// Calcula valor e créditos de uma apresentação.
public interface IPerformanceCalculator
{
    PlayType SupportedType { get; }

    decimal CalculateAmount(Performance performance, Play play);

    int CalculateCredits(Performance performance, Play play);
}