using FitnessAppBackend.Domain.Models;
using FitnessAppBackend.Filters;
using FluentValidation;
using Magicalizer.Domain.Services;
using Magicalizer.Domain.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Platformus.Core.Data.Extensions;

namespace FitnessAppBackend.Services;

/// <summary>
/// Activity service. It replaces the standard service of Magicalizer (it's found as the implementation of the service
/// interface) to save the localizations.
/// </summary>
public class ActivityService : Service<int, Data.Entities.Activity, Activity, ActivityFilter>
{
  /// <summary>
  /// Creates the service.
  /// </summary>
  public ActivityService(DbContext dbContext, IEnumerable<IQueryPrefilter<Data.Entities.Activity, ActivityFilter>>? queryPrefilters = null, IValidator<Activity>? validator = null) : base(dbContext, queryPrefilters, validator)
  {
  }

  /// <inheritdoc/>
  /// <remarks>
  /// Replaces all the localizations if they are set, otherwise keeps them.
  /// </remarks>
  public override async Task EditAsync(Activity activity, CancellationToken cancellationToken = default)
  {
    List<Data.Entities.LocalizedActivity>? localizedActivities = activity.LocalizedActivities?.Select(l => l.ToEntity()).ToList();

    activity.LocalizedActivities = null;

    await this.dbContext.InTransactionAsync(async () => {
      await base.EditAsync(activity, cancellationToken);

      if (localizedActivities == null) return;

      localizedActivities.ForEach(l => l.ActivityId = activity.Id);
      await this.dbContext.ReplaceAsync<Data.Entities.LocalizedActivity>(l => l.ActivityId == activity.Id, localizedActivities, cancellationToken);
    }, cancellationToken);
  }
}
