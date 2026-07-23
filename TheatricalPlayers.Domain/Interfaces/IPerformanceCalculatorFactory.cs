using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Domain.Interfaces;

public interface IPerformanceCalculatorFactory
{
    IPerformanceCalculator Create(Play play);
}