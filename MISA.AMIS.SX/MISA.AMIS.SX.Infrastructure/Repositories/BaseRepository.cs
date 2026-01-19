using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using MISA.AMIS.SX.Core.Common;
using MISA.AMIS.SX.Core.DTOs;
using MISA.AMIS.SX.Core.Enums;
using Microsoft.Extensions.Logging;

namespace MISA.AMIS.SX.Infrastructure.Repositories
{
    /// <summary>
    /// Generic base repository providing helpers for building SQL where/order clauses
    /// based on ColumnAttribute and executing paged queries.
    /// </summary>
    public abstract class BaseRepository
    {
        protected readonly Func<IDbConnection> _connectionFactory;
        protected readonly ILogger? _logger;

        protected BaseRepository(Func<IDbConnection> connectionFactory, ILogger? logger = null)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }
        protected IDbConnection CreateConnection() => _connectionFactory();
        /// <summary>
        /// Chức năng: Bắt đầu một giao dịch cơ sở dữ liệu bất đồng bộ
        /// </summary>
        /// <returns></returns>
        protected async Task<IDbTransaction> BeginTransactionAsync()
        {
            var conn = CreateConnection();
            if (conn.State != ConnectionState.Open) conn.Open();
            return await Task.FromResult(conn.BeginTransaction());
        }
        /// <summary>
        /// Chức năng: Lấy tên cột từ tên thuộc tính của thực thể
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="propName"></param>
        /// <returns></returns>
        protected static string GetColumnNameFromProperty(Type entityType, string propName)
        {
            var prop = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => string.Equals(p.Name, propName, StringComparison.OrdinalIgnoreCase));
            if (prop != null)
            {
                var attr = prop.GetCustomAttribute<ColumnAttribute>();
                if (attr != null) return attr.Name;
                // fallback to snake_case of property name
                return ToSnakeCase(prop.Name);
            }

            // If not found by property, assume caller passed a column name already
            return propName;
        }
        /// <summary>
        /// Chức năng: Lấy danh sách các cột có thể tìm kiếm từ thực entity
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        protected static IEnumerable<string> GetSearchableColumns(Type entityType)
        {
            return entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => new { Prop = p, Attr = p.GetCustomAttribute<ColumnAttribute>() })
                .Where(x => x.Attr != null && x.Attr.Searchable)
                .Select(x => x.Attr!.Name);
        }
        /// <summary>
        /// Chức năng: Lấy danh sách các cột có thể sắp xếp từ thực thể
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        protected static IEnumerable<string> GetSortableColumns(Type entityType)
        {
            return entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => new { Prop = p, Attr = p.GetCustomAttribute<ColumnAttribute>() })
                .Where(x => x.Attr != null && x.Attr.Sortable)
                .Select(x => x.Attr!.Name);
        }
        /// <summary>
        /// Chức năng: Chuẩn hóa tên tham số để tránh ký tự đặc biệt
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string NormalizeParamName(string key)
        {
            // keep letters, numbers and underscore
            var sb = new StringBuilder();
            foreach (var c in key)
            {
                if (char.IsLetterOrDigit(c) || c == '_') sb.Append(c);
                else sb.Append('_');
            }
            return sb.ToString();
        }

        /// <summary>
        /// Chức năng: Xây dựng mệnh đề WHERE hỗ trợ các toán tử đơn giản thông qua hậu tố: __in, __gte, __lte, __eq
        /// string defaults to contains, non-string to equality.
        /// </summary>
        protected (string whereSql, DynamicParameters parameters) BuildWhereFromFilters<T>(IDictionary<string, object?>? filters, string? q = null, IEnumerable<string>? initialClauses = null)
        {
            var entityType = typeof(T);
            var whereClauses = new List<string>();
            var parameters = new DynamicParameters();

            if (initialClauses != null)
            {
                whereClauses.AddRange(initialClauses);
            }

            // Global text search using searchable columns
            if (!string.IsNullOrWhiteSpace(q))
            {
                var searchCols = GetSearchableColumns(entityType).ToList();
                if (searchCols.Any())
                {
                    var parts = searchCols.Select(c => EscapeIdentifier(c) + " LIKE CONCAT('%', @q, '%')").ToList();

                    // Support searching status by Vietnamese text (e.g., "đang sử dụng" / "ngừng sử dụng")
                    var normalized = RemoveDiacritics(q).ToLowerInvariant();
                    bool matchActive = normalized.Contains("dang") || normalized.Contains("su dung") || normalized.Contains("sudung") || normalized.Contains("dangsudung") || normalized.Contains("dang su dung");
                    bool matchInactive = normalized.Contains("ngung") || normalized.Contains("ngung su dung") || normalized.Contains("ngungsudung");

                    if (matchActive)
                    {
                        var statusColumn = GetColumnNameFromProperty(entityType, "Status");
                        parts.Add(EscapeIdentifier(statusColumn) + " = 1");
                    }
                    if (matchInactive)
                    {
                        var statusColumn = GetColumnNameFromProperty(entityType, "Status");
                        parts.Add(EscapeIdentifier(statusColumn) + " = 0");
                    }

                    whereClauses.Add("(" + string.Join(" OR ", parts) + ")");
                    parameters.Add("q", q);
                }
            }

            if (filters != null)
            {
                foreach (var kv in filters)
                {
                    var rawKey = kv.Key;
                    var value = kv.Value;

                    // detect operator suffix
                    var op = "eq";
                    var key = rawKey;
                    if (rawKey.EndsWith("__in", StringComparison.OrdinalIgnoreCase)) { op = "in"; key = rawKey.Substring(0, rawKey.Length - 4); }
                    else if (rawKey.EndsWith("__gte", StringComparison.OrdinalIgnoreCase)) { op = "gte"; key = rawKey.Substring(0, rawKey.Length - 5); }
                    else if (rawKey.EndsWith("__lte", StringComparison.OrdinalIgnoreCase)) { op = "lte"; key = rawKey.Substring(0, rawKey.Length - 5); }
                    else if (rawKey.EndsWith("__eq", StringComparison.OrdinalIgnoreCase)) { op = "eq"; key = rawKey.Substring(0, rawKey.Length - 4); }

                    // Map property name to column name if needed
                    var column = GetColumnNameFromProperty(entityType, key);
                    var paramName = "p_" + NormalizeParamName(key);

                    switch (op)
                    {
                        case "in":
                            // expect IEnumerable
                            if (value is System.Collections.IEnumerable enumVal && !(value is string))
                            {
                                whereClauses.Add($"{EscapeIdentifier(column)} IN @{paramName}");
                                parameters.Add(paramName, value);
                            }
                            else
                            {
                                // fallback to equality
                                whereClauses.Add($"{EscapeIdentifier(column)} = @{paramName}");
                                parameters.Add(paramName, value);
                            }
                            break;
                        case "gte":
                            whereClauses.Add($"{EscapeIdentifier(column)} >= @{paramName}");
                            parameters.Add(paramName, value);
                            break;
                        case "lte":
                            whereClauses.Add($"{EscapeIdentifier(column)} <= @{paramName}");
                            parameters.Add(paramName, value);
                            break;
                        case "eq":
                        default:
                            if (value == null)
                            {
                                whereClauses.Add($"{EscapeIdentifier(column)} IS NULL");
                            }
                            else if (value is string s)
                            {
                                // treat string filters as contains
                                whereClauses.Add($"{EscapeIdentifier(column)} LIKE CONCAT('%', @{paramName}, '%')");
                                parameters.Add(paramName, s);
                            }
                            else
                            {
                                whereClauses.Add($"{EscapeIdentifier(column)} = @{paramName}");
                                parameters.Add(paramName, value);
                            }
                            break;
                    }
                }
            }

            var where = whereClauses.Any() ? string.Join(" AND ", whereClauses) : "1";
            return (where, parameters);
        }
        /// <summary>
        /// Chức năng: Xây dựng mệnh đề ORDER BY với xác thực cột sắp xếp
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sortBy"></param>
        /// <param name="sortDir"></param>
        /// <param name="defaultOrderBy"></param>
        /// <returns></returns>
        protected string BuildOrderBy<T>(string? sortBy, string? sortDir, string defaultOrderBy = "created_at DESC")
        {
            var entityType = typeof(T);

            // Chức năng: Nếu sortBy là "none", trả về chuỗi rỗng để không sắp xếp
            if (string.Equals(sortBy, "none", StringComparison.OrdinalIgnoreCase))
            {
                return "";
            }
            
            if (string.IsNullOrWhiteSpace(sortBy)) 
            {
                return defaultOrderBy;
            }

            // Chức năng: Xác thực cột sắp xếp
            var column = GetColumnNameFromProperty(entityType, sortBy);
            var sortable = GetSortableColumns(entityType).Any(c => string.Equals(c, column, StringComparison.OrdinalIgnoreCase));
            if (!sortable) return defaultOrderBy;

            var dir = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
            return $"{EscapeIdentifier(column)} {dir}";
        }
        /// <summary>
        /// Chức năng: Xây dựng mệnh đề SELECT từ DTO
        /// </summary>
        /// <typeparam name="TDto"></typeparam>
        /// <param name="entityType"></param>
        /// <returns></returns>
        protected string BuildSelectClauseFrom<TDto>(Type entityType)
        {
            var props = typeof(TDto).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var parts = new List<string>();
            foreach (var p in props)
            {
                var column = GetColumnNameFromProperty(entityType, p.Name);
                parts.Add($"{EscapeIdentifier(column)} as {p.Name}");
            }
            return string.Join(", ", parts);
        }
        /// <summary>
        /// Chức năng: Phương thức chung để truy vấn danh sách phân trang
        /// </summary>
        /// <typeparam name="TDto"></typeparam>
        /// <param name="selectClause"></param>
        /// <param name="tableName"></param>
        /// <param name="whereClause"></param>
        /// <param name="parameters"></param>
        /// <param name="orderBy"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected async Task<PagedResult<TDto>> QueryPagedAsync<TDto>(string selectClause, string tableName, string whereClause, DynamicParameters parameters, string orderBy, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
        {
            using var db = _connectionFactory();

            // Count query (portable)
            var countSql = $"SELECT COUNT(1) FROM {EscapeIdentifier(tableName)} WHERE {whereClause};";
            _logger?.LogDebug("Count SQL: {sql}", countSql);

            var total = await db.ExecuteScalarAsync<int>(countSql, parameters);

            // List query - handle empty orderBy (no sorting)
            var orderByClause = string.IsNullOrWhiteSpace(orderBy) ? "" : $" ORDER BY {orderBy}";
            var sql = $@"SELECT {selectClause} FROM {EscapeIdentifier(tableName)} WHERE {whereClause}{orderByClause} LIMIT @PageSize OFFSET @Offset;";
            parameters.Add("PageSize", pageSize);
            parameters.Add("Offset", (pageIndex - 1) * pageSize);

            _logger?.LogDebug("List SQL: {sql}", sql);

            var items = (await db.QueryAsync<TDto>(sql, parameters)).ToList();

            return new PagedResult<TDto>
            {
                Items = items,
                TotalCount = total,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Chức năng: Phương thức chung để truy vấn danh sách phân trang với JOIN bảng người dùng để lấy tên người tạo và người cập nhật
        /// </summary>
        protected async Task<PagedResult<TDto>> QueryPagedWithJoinAsync<TEntity, TDto>(
            Guid tenantId,
            string tableName,
            string tableAlias,
            (string whereSql, DynamicParameters parameters) whereClauseWithParams,
            int pageIndex,
            int pageSize,
            string? sortBy = null,
            string? sortDir = null,
            string defaultOrderBy = "created_at DESC")
            where TEntity : class
            where TDto : class
        {
            using var db = _connectionFactory();

            var (where, parameters) = whereClauseWithParams;

            // Build ORDER BY with table alias prefix
            var orderBy = BuildOrderBy<TEntity>(sortBy, sortDir, $"{tableAlias}.{defaultOrderBy}");
            orderBy = PrefixColumnsWithAlias(orderBy, tableAlias);

            // Prefix WHERE clause with table alias
            var whereClause = PrefixColumnsWithAlias(where, tableAlias);

            // Count query
            var countSql = $@"
SELECT COUNT(1)
FROM `{tableName}` {tableAlias}
WHERE {whereClause};";

            _logger?.LogDebug("Count SQL: {sql}", countSql);
            var total = await db.ExecuteScalarAsync<int>(countSql, parameters);

            // List query with JOIN to app_user for user names
            var selectColumns = BuildSelectColumnsForDto<TDto>(tableAlias, typeof(TEntity));
            var sql = $@"
SELECT 
    {selectColumns},
    creator.`full_name` as CreatedByName,
    updater.`full_name` as UpdatedByName
FROM `{tableName}` {tableAlias}
LEFT JOIN `user` creator ON {tableAlias}.`created_by` = creator.`user_id`
LEFT JOIN `user` updater ON {tableAlias}.`updated_by` = updater.`user_id`
WHERE {whereClause}
ORDER BY {orderBy}
LIMIT @PageSize OFFSET @Offset;";

            parameters.Add("PageSize", pageSize);
            parameters.Add("Offset", (pageIndex - 1) * pageSize);

            _logger?.LogDebug("List SQL: {sql}", sql);

            var items = (await db.QueryAsync<TDto>(sql, parameters)).ToList();

            return new PagedResult<TDto>
            {
                Items = items,
                TotalCount = total,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Chức năng: Tiền tố các cột trong SQL với bí danh bảng   
        /// </summary>
        private string PrefixColumnsWithAlias(string sql, string alias)
        {
            if (string.IsNullOrWhiteSpace(sql)) return sql;

            // Danh sách các cột trong bảng shift
            var columns = new[]
            {
                "shift_id", "tenant_id", "shift_status", "shift_code", "shift_name",
                "description", "created_at", "created_by", "updated_at", "updated_by",
                "start_time", "end_time", "working_hour", "break_hour", "break_start_time", "break_end_time"
            };

            var result = sql;
            foreach (var col in columns)
            {
                // ⭐ Only replace if not already prefixed
                // Pattern: `column` but NOT `alias.column`
                var pattern = $"`{col}`";
                var replacement = $"{alias}.`{col}`";
                
                // Check if already prefixed
                if (!result.Contains($"{alias}.`{col}`"))
                {
                    result = result.Replace(pattern, replacement);
                }
            }

            return result;
        }

        /// <summary>
        /// Chức năng: Xây dựng danh sách các cột SELECT từ DTO với bí danh bảng
        /// </summary>
        private string BuildSelectColumnsForDto<TDto>(string tableAlias, Type entityType)
        {
            var dtoType = typeof(TDto);
            var properties = dtoType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            var columns = new List<string>();
            foreach (var prop in properties)
            {
                // Skip user name properties (handled separately)
                if (prop.Name == "CreatedByName" || prop.Name == "UpdatedByName")
                    continue;

                // Map property name to column name using ColumnAttribute on entity
                var columnName = GetColumnNameFromProperty(entityType, prop.Name);
                columns.Add($"{tableAlias}.`{columnName}` as {prop.Name}");
            }

            return string.Join(",\n    ", columns);
        }
        /// <summary>
        /// Chức năng: Escape SQL identifier (table/column names) with backticks
        /// </summary>
        /// <param name="identifier"></param>
        /// <returns></returns>
        protected static string EscapeIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier)) return identifier;
            // if already contains dot (schema.table) escape each part
            var parts = identifier.Split('.');
            for (int i = 0; i < parts.Length; i++)
            {
                var p = parts[i].Trim();
                if (!p.StartsWith("`") && !p.EndsWith("`"))
                {
                    // remove backticks inside
                    p = p.Replace("`", "");
                    parts[i] = "`" + p + "`";
                }
            }
            return string.Join('.', parts);
        }
        /// <summary>
        /// Chức năng: Chuyển đổi chuỗi sang snake_case
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private static string ToSnakeCase(string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            var sb = new StringBuilder();
            for (int i = 0; i < str.Length; i++)
            {
                var c = str[i];
                if (char.IsUpper(c))
                {
                    if (i > 0) sb.Append('_');
                    sb.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Chức năng: Xây dựng mệnh đề WHERE nâng cao từ danh sách tiêu chí lọc
        /// </summary>
        protected (string whereSql, DynamicParameters parameters) BuildAdvancedWhere<T>(
            IEnumerable<FilterCriteria>? filters, 
            IEnumerable<string>? initialClauses = null)
        {
            var entityType = typeof(T);
            var whereClauses = new List<string>();
            var parameters = new DynamicParameters();

            if (initialClauses != null)
            {
                whereClauses.AddRange(initialClauses);
            }

            if (filters == null || !filters.Any())
            {
                var where = whereClauses.Any() ? string.Join(" AND ", whereClauses) : "1";
                return (where, parameters);
            }

            var filterIndex = 0;
            foreach (var filter in filters)
            {
                if (string.IsNullOrWhiteSpace(filter.Field)) continue;

                // Map property name to column name
                var column = GetColumnNameFromProperty(entityType, filter.Field);
                var paramName = $"filter_{filterIndex}";

                // ⭐ Convert JsonElement to actual value type
                var actualValue = ConvertFilterValue(filter.Value);

                var clause = BuildFilterClause(column, filter.Operator, actualValue, paramName, parameters);
                
                if (!string.IsNullOrEmpty(clause))
                {
                    whereClauses.Add(clause);
                }

                filterIndex++;
            }

            var finalWhere = whereClauses.Any() ? string.Join(" AND ", whereClauses) : "1";
            return (finalWhere, parameters);
        }

        /// <summary>
        /// Chức năng: Convert JsonElement hoặc object sang giá trị thực để Dapper có thể bind
        /// </summary>
        private static object? ConvertFilterValue(object? value)
        {
            if (value == null) return null;

            // ⭐ Handle System.Text.Json.JsonElement
            if (value.GetType().FullName == "System.Text.Json.JsonElement")
            {
                var jsonElement = (System.Text.Json.JsonElement)(object)value;
                
                return jsonElement.ValueKind switch
                {
                    System.Text.Json.JsonValueKind.String => jsonElement.GetString(),
                    System.Text.Json.JsonValueKind.Number => jsonElement.TryGetInt32(out var intVal) 
                        ? (object)intVal 
                        : jsonElement.TryGetInt64(out var longVal)
                            ? (object)longVal
                            : (object)jsonElement.GetDecimal(),
                    System.Text.Json.JsonValueKind.True => true,
                    System.Text.Json.JsonValueKind.False => false,
                    System.Text.Json.JsonValueKind.Null => null,
                    System.Text.Json.JsonValueKind.Array => jsonElement.EnumerateArray()
                        .Select(x => ConvertFilterValue(x))
                        .Where(x => x != null)
                        .ToList(),
                    _ => jsonElement.ToString()
                };
            }

            return value;
        }

        /// <summary>
        /// Chức năng: Xây dựng mệnh đề lọc cho một tiêu chí lọc
        /// </summary>
        private string BuildFilterClause(
            string column, 
            FilterOperator filterOperator, 
            object? value, 
            string paramName, 
            DynamicParameters parameters)
        {
            var escapedColumn = EscapeIdentifier(column);

            switch (filterOperator)
            {
                case FilterOperator.Contains:
                    if (value is string s)
                    {
                        parameters.Add(paramName, s);
                        return $"{escapedColumn} LIKE CONCAT('%', @{paramName}, '%')";
                    }
                    break;

                case FilterOperator.NotContains:
                    if (value is string ns)
                    {
                        parameters.Add(paramName, ns);
                        return $"{escapedColumn} NOT LIKE CONCAT('%', @{paramName}, '%')";
                    }
                    break;

                case FilterOperator.StartsWith:
                    if (value is string sw)
                    {
                        parameters.Add(paramName, sw);
                        return $"{escapedColumn} LIKE CONCAT(@{paramName}, '%')";
                    }
                    break;

                case FilterOperator.EndsWith:
                    if (value is string ew)
                    {
                        parameters.Add(paramName, ew);
                        return $"{escapedColumn} LIKE CONCAT('%', @{paramName})";
                    }
                    break;

                case FilterOperator.Equals:
                    if (value != null)
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} = @{paramName}";
                    }
                    break;

                case FilterOperator.NotEquals:
                    if (value != null)
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} <> @{paramName}";
                    }
                    break;

                case FilterOperator.GreaterThan:
                    if (value != null)
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} > @{paramName}";
                    }
                    break;

                case FilterOperator.GreaterThanOrEqual:
                    if (value != null)
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} >= @{paramName}";
                    }
                    break;

                case FilterOperator.LessThan:
                    if (value != null)
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} < @{paramName}";
                    }
                    break;

                case FilterOperator.LessThanOrEqual:
                    if (value != null)
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} <= @{paramName}";
                    }
                    break;

                case FilterOperator.In:
                    if (value is System.Collections.IEnumerable enumerable && !(value is string))
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} IN @{paramName}";
                    }
                    break;

                case FilterOperator.NotIn:
                    if (value is System.Collections.IEnumerable notInEnum && !(value is string))
                    {
                        parameters.Add(paramName, value);
                        return $"{escapedColumn} NOT IN @{paramName}";
                    }
                    break;

                case FilterOperator.IsNull:
                    return $"{escapedColumn} IS NULL";

                case FilterOperator.IsNotNull:
                    return $"{escapedColumn} IS NOT NULL";
            }

            return string.Empty;
        }

        #region Internal Helpers
        /// <summary>
        /// Chức năng: Phương thức chung để chèn một thực entity và trả về ID được tạo (nếu có)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="tableName"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected async Task<Guid> InsertAsync<T>(T entity, string tableName, CancellationToken cancellationToken = default)
        {
            using var db = _connectionFactory();

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var columns = new List<string>();
            var values = new List<string>();
            var parameters = new DynamicParameters();

            PropertyInfo? idProp = null;
            object? idValue = null;
            foreach (var p in props)
            {
                // Ignore any navigation properties (complex objects)
                if (p.PropertyType.IsClass && p.PropertyType != typeof(string))
                    continue;

                var column = GetColumnNameFromProperty(typeof(T), p.Name);
                columns.Add(EscapeIdentifier(column));
                var paramName = "@" + NormalizeParamName(p.Name);
                values.Add(paramName);
                var val = p.GetValue(entity);
                parameters.Add(paramName, val);

                if (string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase))
                {
                    idProp = p;
                    idValue = val;
                }
            }

            var sql = $"INSERT INTO {EscapeIdentifier(tableName)} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)});";
            _logger?.LogDebug("Insert SQL: {sql}", sql);

            await db.ExecuteAsync(sql, parameters);

            // If entity has an Id property and it is a non-empty Guid, return it
            if (idProp != null && idValue is Guid guid && guid != Guid.Empty)
            {
                return guid;
            }

            // Unable to determine a Guid id generated by DB; return Guid.Empty
            return Guid.Empty;
        }
        /// <summary>
        /// Chức năng: Phương thức chung để cập nhật một thực thể dựa trên mệnh đề WHERE tùy chỉnh
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="tableName"></param>
        /// <param name="whereClause"></param>
        /// <param name="whereParameters"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected async Task<int> UpdateAsync<T>(T entity, string tableName, string whereClause, DynamicParameters whereParameters, CancellationToken cancellationToken = default)
        {
            using var db = _connectionFactory();

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var sets = new List<string>();
            var parameters = new DynamicParameters();

            // ⭐ Get existing parameter names from whereParameters to avoid duplicates
            var existingParams = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var paramName in whereParameters.ParameterNames)
            {
                existingParams.Add(paramName);
            }

            // ⭐ Log debug info
            _logger?.LogInformation("=== UpdateAsync Debug ===");
            _logger?.LogInformation("Entity Type: {type}", typeof(T).Name);
            _logger?.LogInformation("Table: {table}", tableName);
            _logger?.LogInformation("WHERE Clause: {where}", whereClause);
            _logger?.LogInformation("WHERE Parameters: {params}", string.Join(", ", whereParameters.ParameterNames));

            foreach (var p in props)
            {
                // Ignore any navigation properties (complex objects)
                if (p.PropertyType.IsClass && p.PropertyType != typeof(string))
                    continue;

                var column = GetColumnNameFromProperty(typeof(T), p.Name);
                var paramName = NormalizeParamName(p.Name);
                
                // ⭐ Skip both SET clause and parameter if already in whereParameters
                if (!existingParams.Contains(paramName))
                {
                    sets.Add($"{EscapeIdentifier(column)} = @{paramName}");
                    parameters.Add($"@{paramName}", p.GetValue(entity));
                }
                else
                {
                    _logger?.LogWarning("Skipping property {prop} (param: {param}) - already in WHERE", p.Name, paramName);
                }
            }

            if (!sets.Any())
            {
                _logger?.LogError("No SET clauses generated - all properties were in WHERE parameters!");
                throw new InvalidOperationException("No columns to update - all entity properties are in WHERE clause.");
            }

            var sql = $"UPDATE {EscapeIdentifier(tableName)} SET {string.Join(", ", sets)} WHERE {whereClause};";
            _logger?.LogInformation("Update SQL: {sql}", sql);

            // merge where parameters into parameters
            parameters.AddDynamicParams(whereParameters);

            // ⭐ Log all final parameters
            _logger?.LogInformation("Final Parameters: {params}", string.Join(", ", parameters.ParameterNames));

            var affectedRows = await db.ExecuteAsync(sql, parameters);
            
            _logger?.LogInformation("Affected Rows: {rows}", affectedRows);

            return affectedRows;
        }
        /// <summary>
        /// Chức năng: Phương thức chung để xóa mềm bản ghi dựa trên mệnh đề WHERE tùy chỉnh
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="whereClause"></param>
        /// <param name="whereParameters"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected async Task<int> SoftDeleteAsync(string tableName, string whereClause, DynamicParameters whereParameters, CancellationToken cancellationToken = default)
        {
            using var db = _connectionFactory();

            // Default generic soft-delete is not available; perform hard delete by default
            var sql = $"DELETE FROM {EscapeIdentifier(tableName)} WHERE {whereClause};";
            _logger?.LogDebug("SoftDelete(as delete) SQL: {sql}", sql);

            var affectedRows = await db.ExecuteAsync(sql, whereParameters);

            return affectedRows;
        }

        /// <summary>
        /// Chức năng: Phương thức chung để lấy bản ghi theo ID
        /// </summary>
        protected async Task<T?> GetByIdAsync<T>(Guid tenantId, Guid id, string tableName) where T : class
        {
            using var db = _connectionFactory();

            var idColumn = GetColumnNameFromProperty(typeof(T), "Id");

            // ⭐ Build explicit SELECT clause instead of SELECT *
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var selectColumns = new List<string>();
            
            foreach (var prop in props)
            {
                // Skip navigation properties
                if (prop.PropertyType.IsClass && prop.PropertyType != typeof(string))
                    continue;
                
                var columnName = GetColumnNameFromProperty(typeof(T), prop.Name);
                selectColumns.Add($"`{columnName}` AS {prop.Name}");
            }

            var selectClause = string.Join(", ", selectColumns);

            var sql = $"SELECT {selectClause} FROM `{tableName}` WHERE `tenant_id` = @TenantId AND `{idColumn}` = @Id";
            
            _logger?.LogInformation("GetByIdAsync SQL: {sql}", sql);
            
            var result = await db.QueryFirstOrDefaultAsync<T>(sql, new { TenantId = tenantId, Id = id });
            
            if (result == null)
            {
                _logger?.LogWarning("GetByIdAsync - No record found for TenantId: {tenantId}, Id: {id}", tenantId, id);
            }
            else
            {
                _logger?.LogInformation("GetByIdAsync - Record found successfully");
            }
            
            return result;
        }

        /// <summary>
        /// Generic method to check if record exists by field value
        /// </summary>
        protected async Task<bool> ExistsAsync<T>(
            Guid tenantId, 
            string fieldName, 
            object fieldValue, 
            string tableName,
            Guid? excludeId = null) where T : class
        {
            using var db = _connectionFactory();
            
            var idColumn = GetColumnNameFromProperty(typeof(T), "Id");

            var sql = $@"
SELECT COUNT(1) 
FROM `{tableName}` 
WHERE `tenant_id` = @TenantId 
  AND `{fieldName}` = @FieldValue ";

            if (excludeId.HasValue)
            {
                sql += $" AND `{idColumn}` <> @ExcludeId";
            }

            var parameters = new DynamicParameters();
            parameters.Add("TenantId", tenantId);
            parameters.Add("FieldValue", fieldValue);
            if (excludeId.HasValue)
            {
                parameters.Add("ExcludeId", excludeId.Value);
            }

            _logger?.LogDebug("ExistsAsync SQL: {sql}", sql);
            var count = await db.ExecuteScalarAsync<int>(sql, parameters);
            return count > 0;
        }

        /// <summary>
        /// Chức năng: Phương thức chung để xóa mềm hàng loạt bản ghi
        /// </summary>
        protected async Task<int> BulkSoftDeleteAsync<T>(
            Guid tenantId, 
            IEnumerable<Guid> ids, 
            Guid deletedBy, 
            string tableName) where T : class
        {
            if (ids == null || !ids.Any())
            {
                return 0;
            }

            using var db = _connectionFactory();
            var idColumn = GetColumnNameFromProperty(typeof(T), "Id");

            // Perform hard delete: remove rows from table
            var sql = $@"
DELETE FROM `{tableName}`
WHERE `tenant_id` = @TenantId
  AND `{idColumn}` IN @Ids";

            var parameters = new DynamicParameters();
            parameters.Add("TenantId", tenantId);
            parameters.Add("Ids", ids.ToArray());
            parameters.Add("DeletedBy", deletedBy);

            _logger?.LogDebug("BulkSoftDeleteAsync (hard delete) SQL: {sql}", sql);
            return await db.ExecuteAsync(sql, parameters);
        }

        /// <summary>
        /// Chức năng: Phương thức chung để cập nhật hàng loạt một trường
        /// </summary>
        protected async Task<int> BulkUpdateFieldAsync<T>(
            Guid tenantId,
            IEnumerable<Guid> ids,
            string fieldName,
            object fieldValue,
            Guid updatedBy,
            string tableName) where T : class
        {
            if (ids == null || !ids.Any())
            {
                return 0;
            }

            using var db = _connectionFactory();
            var idColumn = GetColumnNameFromProperty(typeof(T), "Id");
            var sql = $"UPDATE `{tableName}` SET `{fieldName}` = @FieldValue, `updated_by` = @UpdatedBy, `updated_at` = NOW() WHERE `tenant_id` = @TenantId AND `{idColumn}` IN @Ids";

            var parameters = new DynamicParameters();
            parameters.Add("TenantId", tenantId);
            parameters.Add("Ids", ids.ToArray());
            parameters.Add("FieldValue", fieldValue);
            parameters.Add("UpdatedBy", updatedBy);

            _logger?.LogDebug("BulkUpdateFieldAsync SQL: {sql}", sql);
            return await db.ExecuteAsync(sql, parameters);
        }

        /// <summary>
        /// Chức năng: Phương thức chung để cập nhật hàng loạt nhiều trường
        /// </summary>
        protected async Task<int> BulkUpdateFieldsAsync<T>(
            Guid tenantId,
            IEnumerable<Guid> ids,
            Dictionary<string, object> fields,
            Guid updatedBy,
            string tableName) where T : class
        {
            if (ids == null || !ids.Any() || fields == null || !fields.Any())
            {
                return 0;
            }

            using var db = _connectionFactory();

            // Build SET clause dynamically
            var setClauses = fields.Select((kvp, index) => $"`{kvp.Key}` = @Field{index}");
            var setClause = string.Join(", ", setClauses);

            var idColumn = GetColumnNameFromProperty(typeof(T), "Id");

            var sql = $@"
UPDATE `{tableName}` 
SET {setClause}, 
    `updated_by` = @UpdatedBy, 
    `updated_at` = NOW() 
WHERE `tenant_id` = @TenantId 
  AND `{idColumn}` IN @Ids ";

            var parameters = new DynamicParameters();
            parameters.Add("TenantId", tenantId);
            parameters.Add("Ids", ids.ToArray());
            parameters.Add("UpdatedBy", updatedBy);

            int fieldIndex = 0;
            foreach (var kvp in fields)
            {
                parameters.Add($"Field{fieldIndex}", kvp.Value);
                fieldIndex++;
            }

            _logger?.LogDebug("BulkUpdateFieldsAsync SQL: {sql}", sql);
            return await db.ExecuteAsync(sql, parameters);
        }

        #endregion

        /// <summary>
        /// Chức năng: Hàm trợ giúp để loại bỏ dấu câu tiếng Việt trong chuỗi
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }
    }
}
