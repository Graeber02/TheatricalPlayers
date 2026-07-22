using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Interfaces;

// Calcula valor e créditos de uma apresentação.
public interface IPerformanceCalculator
{
    decimal CalculateAmount();

    int CalculateCredits();
}