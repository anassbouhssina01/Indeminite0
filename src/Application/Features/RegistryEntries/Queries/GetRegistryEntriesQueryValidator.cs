using FluentValidation;

namespace IndemnitySystem.Application.Features.RegistryEntries.Queries;

public class GetRegistryEntriesQueryValidator : AbstractValidator<GetRegistryEntriesQuery>
{
    public GetRegistryEntriesQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Le numéro de page doit être supérieur ou égal à 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(5, 100).WithMessage("La taille de la page doit être comprise entre 5 et 100.");

        RuleFor(x => x.StatusFilter)
            .MaximumLength(50).WithMessage("Le filtre de statut ne peut pas dépasser 50 caractères.");
    }
}
