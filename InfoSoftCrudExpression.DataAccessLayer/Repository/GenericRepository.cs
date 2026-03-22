using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftCrudExpression.DataAccessLayer.Repository
{
    //public class GenericRepository<TEntity>(HrmsContext context) : IGenericRepository<TEntity> where TEntity : class
    //{

    //    internal DbSet<TEntity> _dbSet = context.Set<TEntity>();
    //    public virtual IEnumerable<TEntity> Get(
    //        Expression<Func<TEntity, bool>>? filter = null,
    //        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
    //        string includeProperties = "")
    //    {
    //        try
    //        {
    //            IQueryable<TEntity> query = _dbSet;

    //            if (filter != null)
    //            {
    //                query = query.Where(filter);
    //            }

    //            foreach (var includeProperty in includeProperties.Split
    //                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
    //            {
    //                query = query.Include(includeProperty);
    //            }

    //            if (orderBy != null)
    //            {
    //                return orderBy(query).ToList();
    //            }
    //            else
    //            {
    //                return query.ToList();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //            throw;
    //        }

    //    }
    //    public virtual TEntity? GetByID(object id)
    //    {
    //        try
    //        {
    //            return _dbSet.Find(id);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //            return null;
    //        }

    //    }

    //    public virtual void Insert(TEntity entity)
    //    {
    //        try
    //        {
    //            _dbSet.Add(entity);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }

    //    }

    //    public virtual void Delete(object id)
    //    {
    //        try
    //        {
    //            TEntity? entityToDelete = _dbSet.Find(id);
    //            if (entityToDelete != null)
    //            {
    //                Delete(entityToDelete);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }

    //    }

    //    public virtual void Delete(TEntity entityToDelete)
    //    {
    //        try
    //        {
    //            if (context.Entry(entityToDelete).State == EntityState.Detached)
    //            {
    //                _dbSet.Attach(entityToDelete);
    //            }
    //            _dbSet.Remove(entityToDelete);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }

    //    }

    //    public virtual void Update(TEntity entityToUpdate)
    //    {
    //        try
    //        {
    //            _dbSet.Attach(entityToUpdate);
    //            context.Entry(entityToUpdate).State = EntityState.Modified;
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }

    //    }
    //    public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, string includeProperties = "")
    //    {
    //        try
    //        {
    //            IQueryable<TEntity> query = _dbSet;

    //            if (filter != null)
    //            {
    //                query = query.Where(filter);
    //            }

    //            foreach (var includeProperty in includeProperties.Split
    //                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
    //            {
    //                query = query.Include(includeProperty);
    //            }

    //            if (orderBy != null)
    //            {
    //                return await orderBy(query).ToListAsync();
    //            }
    //            else
    //            {
    //                return await query.ToListAsync();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //            throw;
    //        }

    //    }

    //    public async Task<TEntity?> GetByIDAsync(dynamic id)
    //    {
    //        try
    //        {
    //            return await _dbSet.FindAsync(id)!;
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //            return null;
    //        }

    //    }


    //    public async Task InsertAsync(TEntity entity)
    //    {
    //        try
    //        {
    //            await _dbSet.AddAsync(entity);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }

    //    }

    //    public async Task InsertRangeAsync(List<TEntity> entities)
    //    {
    //        try
    //        {
    //            await _dbSet.AddRangeAsync(entities);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }
    //    }
    //    public async Task DeleteAsync(dynamic id)
    //    {
    //        try
    //        {
    //            TEntity? entity = await _dbSet.FindAsync(id);
    //            if (entity != null)
    //            {
    //                await DeleteAsync(entity);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }

    //    }
    //    public async Task DeleteAsync(TEntity? entity)
    //    {
    //        try
    //        {
    //            if (entity == null)
    //            {
    //                throw new ArgumentNullException(nameof(entity));
    //            }

    //            if (context.Entry(entity).State == EntityState.Detached)
    //            {
    //                // Attach only if the entity is not null
    //                await Task.Run(() => _dbSet.Attach(entity));
    //            }

    //            _dbSet.Remove(entity);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //        }
    //    }
    //    public async Task UpdateAsync(TEntity entity)
    //    {
    //        try
    //        {
    //            if (entity == null)
    //            {
    //                throw new ArgumentNullException(nameof(entity));
    //            }

    //            _dbSet.Attach(entity);
    //            context.Entry(entity).State = EntityState.Modified;
    //            await Task.CompletedTask; // Mimic async behavior if needed
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //            throw;
    //        }
    //    }
    //    public async Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate)
    //    {
    //        try
    //        {
    //            return await _dbSet.FirstOrDefaultAsync(predicate);
    //        }
    //        catch (Exception ex)
    //        {
    //            _ = ex.Message;
    //            throw;
    //        }
    //    }

    //    //public Task<UserMaster> GetFirstOrDefaultAsync(Func<object, bool> value)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}
    //}
}
