using FluentValidation;
using Valori.Transactions.Application.Common;
using Valori.Transactions.Application.Transactions.Dtos;

namespace Valori.Transactions.Application.Transactions.Validators;

/// <summary>
/// Validação de entrada do POST /transactions/process (FluentValidation).
/// Cobre as decisões D5 (domínio de método/bandeira) e D7 (value &gt; 0).
/// </summary>
public sealed class ProcessTransactionRequestValidator : AbstractValidator<ProcessTransactionRequest>
{
    public ProcessTransactionRequestValidator()
    {
        RuleFor(x => x.Nsu)
            .NotEmpty().WithMessage("O campo 'nsu' é obrigatório.");

        RuleFor(x => x.MerchantId)
            .NotEmpty().WithMessage("O campo 'merchantId' é obrigatório.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("O campo 'paymentMethod' é obrigatório.")
            .Must(v => PaymentEnums.TryParsePaymentMethod(v, out _))
            .WithMessage("O campo 'paymentMethod' deve ser 'credito' ou 'debito'.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("O campo 'brand' é obrigatório.")
            .Must(v => PaymentEnums.TryParseBrand(v, out _))
            .WithMessage("O campo 'brand' deve ser 'Visa', 'Mastercard' ou 'Elo'.");

        RuleFor(x => x.Value)
            .GreaterThan(0).WithMessage("O campo 'value' deve ser um inteiro positivo em centavos (D7).");

        RuleFor(x => x.PaymentDate)
            .NotEmpty().WithMessage("O campo 'paymentDate' é obrigatório.");
    }
}
