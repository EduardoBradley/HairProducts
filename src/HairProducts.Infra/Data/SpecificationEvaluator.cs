using System.Linq.Expressions;
using HairProducts.Core.Entities;
using HairProducts.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HairProducts.Infra.Data;

internal class SpecificationEvaluator<T> where T : BaseEntity
{
  public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> specification)
  {
    var queryable = inputQuery;
    if (specification.Criteria.Count > 0)
    {
      foreach (var criteria in specification.Criteria)
      {
        queryable = queryable.Where(criteria);
      }
    }

    queryable = specification.Includes.Aggregate(queryable, (IQueryable<T> current, Expression<Func<T, object>> include) => current.Include(include));
    queryable = specification.IncludeStrings.Aggregate(queryable, (IQueryable<T> current, string include) => current.Include(include));
    queryable = queryable.OrderBy(specification.OrderBy);

    queryable = queryable.GroupBy(specification.GroupBy).SelectMany((IGrouping<object, T> x) => x);

    if (specification.IsPagingEnabled)
    {
      queryable = queryable.Skip(specification.Skip).Take(specification.Take);
    }

    return queryable;
  }
}
