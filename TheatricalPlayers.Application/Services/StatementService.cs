using TheatricalPlayers.Application.DTOs;
using TheatricalPlayers.Application.Enums;
using TheatricalPlayers.Application.Interfaces;
using TheatricalPlayers.Domain.Entities;
using TheatricalPlayers.Domain.Exceptions;
using TheatricalPlayers.Domain.Factories;
using TheatricalPlayers.Domain.Interfaces;

namespace TheatricalPlayers.Application.Services;

/// <summary>
/// Responsável por orquestrar a geração do Statement.
/// </summary>
public class StatementService : IStatementService
{
    private readonly IPlayRepository _repository;
    private readonly IStatementBuilderFactory _factory;
    private readonly IPerformanceCalculatorFactory _calculatorFactory;

    public StatementService(
        IPlayRepository repository,
        IStatementBuilderFactory factory,
        IPerformanceCalculatorFactory calculatorFactory)
    {
        _repository = repository;
        _factory = factory;
        _calculatorFactory = calculatorFactory;
    }

    public async Task<StatementResponse> GenerateStatementAsync(
        InvoiceRequest invoice)
    {
        return await GenerateAsync(
            invoice,
            StatementFormat.Text);
    }

    public async Task<string> GenerateXmlAsync(
        InvoiceRequest invoice)
    {
        var response = await GenerateAsync(
            invoice,
            StatementFormat.Xml);

        return response.Statement;
    }

    /// <summary>
    /// Método responsável por gerar qualquer formato de saída.
    /// </summary>
    public async Task<StatementResponse> GenerateAsync(
        InvoiceRequest request,
        StatementFormat format)
    {
        var builder = _factory.Create(format);

        var invoice = MapInvoice(request);

        decimal total = 0;

        int credits = 0;

        builder.Start(invoice.Customer);

        foreach (var performance in invoice.Performances)
        {
            var play = await _repository.GetByIdAsync(
                performance.PlayId);

            if (play is null)
            {
                throw new PlayNotFoundException(
                    performance.PlayId);
            }

            var calculator = _calculatorFactory.Create(play);

            var amount = calculator.CalculateAmount(performance, play);
            var performanceCredits = calculator.CalculateCredits(performance, play);

            total += amount;

            credits += performanceCredits;

            builder.AddPerformance(
                play.Name,
                amount,
                performanceCredits,
                performance.Audience);
        }

        builder.Finish(total, credits);

        return new StatementResponse
        {
            Statement = builder.Build()
        };
    }

    /// <summary>
    /// Converte DTO em Entidade.
    /// </summary>
    public static Invoice MapInvoice(
        InvoiceRequest request)
    {
        return new Invoice
        {
            Customer = request.Customer,

            Performances = request.Performances
                .Select(p => new Performance
                {
                    PlayId = p.PlayId,
                    Audience = p.Audience
                })
                .ToList()
        };
    }
}