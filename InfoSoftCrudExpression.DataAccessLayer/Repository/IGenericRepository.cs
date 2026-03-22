using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftCrudExpression.DataAccessLayer.Repository
{
    //public interface IGenericRepository<TEntity> where TEntity : class
    //{
    //    /// <summary>
    //    /// these methode are use without the async await
    //    /// </summary>
    //    #region  whioutAsync
    //    public IEnumerable<TEntity> Get(
    //         Expression<Func<TEntity, bool>>? filter = null,
    //         Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
    //         string includeProperties = "");
    //    public TEntity? GetByID(object id);
    //    public void Insert(TEntity entity);
    //    public void Delete(object id);
    //    public void Delete(TEntity entityToDelete);
    //    public void Update(TEntity entityToUpdate);
    //    #endregion

    //    /// <summary>
    //    /// these methode are using the async awiat
    //    /// </summary>
    //    #region useAsync
    //    public Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, string includeProperties = "");

    //    public Task<TEntity?> GetByIDAsync(dynamic id);
    //    public Task InsertAsync(TEntity entity);
    //    public Task InsertRangeAsync(List<TEntity> entities);
    //    public Task DeleteAsync(dynamic id);
    //    public Task DeleteAsync(TEntity? entity);
    //    public Task UpdateAsync(TEntity entityToUpdate);
    //    Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate);
    //   // Task<UserMaster> GetFirstOrDefaultAsync(Func<object, bool> value);


    //    #endregion


    //}
}
