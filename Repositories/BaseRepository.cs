using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using pg_findar.Data;
using pg_findar.Entities;

namespace pg_findar.Repositories
{
    /// <summary>
    /// Abstract generic repository. The shared CRUD plumbing lives here once; each concrete repository
    /// only describes its table, its SELECT and how a row maps to an entity (Abstraction + Inheritance).
    /// </summary>
    public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected abstract string TableName { get; }
        protected abstract string KeyName { get; }
        protected abstract string SelectSql { get; }
        protected abstract string DefaultOrder { get; }
        protected abstract T Map(IDataRecord record);

        public abstract int Insert(T entity);
        public abstract bool Update(T entity);

        /// <summary>Key column as written in SELECT (may carry a table alias, e.g. b.BookingId).</summary>
        protected virtual string KeyAlias { get { return KeyName; } }

        public virtual List<T> GetAll()
        {
            return DbHelper.Query<T>(SelectSql + DefaultOrder, Map);
        }

        public virtual T GetById(int id)
        {
            string sql = SelectSql + " WHERE " + KeyAlias + " = @id";
            return DbHelper.Query<T>(sql, Map, DbHelper.Param("@id", id)).FirstOrDefault();
        }

        public virtual bool Delete(int id)
        {
            string sql = "DELETE FROM " + TableName + " WHERE " + KeyName + " = @id";
            return DbHelper.Execute(sql, DbHelper.Param("@id", id)) > 0;
        }

        public virtual int Count()
        {
            return DbHelper.Scalar<int>("SELECT COUNT(*) FROM " + TableName);
        }

        /// <summary>How many rows were created in [from, to).</summary>
        public int CountCreatedBetween(DateTime from, DateTime to)
        {
            try
            {
                string col = "CreatedDate";
                if (string.Equals(TableName, "Users", StringComparison.OrdinalIgnoreCase)) col = "createdAt";
                else if (string.Equals(TableName, "booking", StringComparison.OrdinalIgnoreCase)) col = "BookingDate";
                else if (string.Equals(TableName, "reviews", StringComparison.OrdinalIgnoreCase)) col = "ReviewDate";
                return DbHelper.Scalar<int>(
                    "SELECT COUNT(*) FROM " + TableName + " WHERE " + col + " >= @f AND " + col + " < @t",
                    DbHelper.Param("@f", from), DbHelper.Param("@t", to));
            }
            catch { return 0; }
        }

        /// <summary>Runs the base SELECT with an optional dynamic WHERE built from the filter lists.</summary>
        protected List<T> Filtered(List<string> where, List<SqlParameter> parameters)
        {
            string sql = SelectSql;
            if (where.Count > 0) sql += " WHERE " + string.Join(" AND ", where);
            sql += DefaultOrder;
            return DbHelper.Query<T>(sql, Map, parameters.ToArray());
        }
    }
}
