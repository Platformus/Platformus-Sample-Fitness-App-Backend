using FitnessAppBackend.Domain.Models;
using FitnessAppBackend.Filters;
using FluentValidation;
using Magicalizer.Domain.Services;
using Magicalizer.Domain.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Platformus.Core.Data.Extensions;

namespace FitnessAppBackend.Services;

/// <summary>
/// Trainer service. It replaces the standard service of Magicalizer (it's found as the implementation of the service
/// interface) to save the localizations.
/// </summary>
public class TrainerService : Service<int, Data.Entities.Trainer, Trainer, TrainerFilter>
{
  /// <summary>
  /// Creates the service.
  /// </summary>
  public TrainerService(DbContext dbContext, IEnumerable<IQueryPrefilter<Data.Entities.Trainer, TrainerFilter>>? queryPrefilters = null, IValidator<Trainer>? validator = null) : base(dbContext, queryPrefilters, validator)
  {
  }

  /// <inheritdoc/>
  /// <remarks>
  /// Replaces all the localizations if they are set, otherwise keeps them.
  /// </remarks>
  public override async Task EditAsync(Trainer trainer, CancellationToken cancellationToken = default)
  {
    List<Data.Entities.LocalizedTrainer>? localizedTrainers = trainer.LocalizedTrainers?.Select(l => l.ToEntity()).ToList();

    trainer.LocalizedTrainers = null;

    await this.dbContext.InTransactionAsync(async () => {
      await base.EditAsync(trainer, cancellationToken);

      if (localizedTrainers == null) return;

      localizedTrainers.ForEach(l => l.TrainerId = trainer.Id);
      await this.dbContext.ReplaceAsync<Data.Entities.LocalizedTrainer>(l => l.TrainerId == trainer.Id, localizedTrainers, cancellationToken);
    }, cancellationToken);
  }
}
