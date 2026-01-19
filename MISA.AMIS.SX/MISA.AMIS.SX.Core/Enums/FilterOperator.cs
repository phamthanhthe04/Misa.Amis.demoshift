namespace MISA.AMIS.SX.Core.Enums
{
    /// <summary>
    /// Các toán t? l?c nâng cao
    /// </summary>
    public enum FilterOperator
    {
        /// <summary>
        /// Ch?a (LIKE '%value%')
        /// </summary>
        Contains = 0,
        
        /// <summary>
        /// Không ch?a (NOT LIKE '%value%')
        /// </summary>
        NotContains = 1,
        
        /// <summary>
        /// B?t ??u v?i (LIKE 'value%')
        /// </summary>
        StartsWith = 2,
        
        /// <summary>
        /// K?t thúc v?i (LIKE '%value')
        /// </summary>
        EndsWith = 3,
        
        /// <summary>
        /// B?ng (=)
        /// </summary>
        Equals = 4,
        
        /// <summary>
        /// Khác (<>)
        /// </summary>
        NotEquals = 5,
        
        /// <summary>
        /// L?n h?n (>)
        /// </summary>
        GreaterThan = 6,
        
        /// <summary>
        /// L?n h?n ho?c b?ng (>=)
        /// </summary>
        GreaterThanOrEqual = 7,
        
        /// <summary>
        /// Nh? h?n (<)
        /// </summary>
        LessThan = 8,
        
        /// <summary>
        /// Nh? h?n ho?c b?ng (<=)
        /// </summary>
        LessThanOrEqual = 9,
        
        /// <summary>
        /// Trong danh sách (IN)
        /// </summary>
        In = 10,
        
        /// <summary>
        /// Không trong danh sách (NOT IN)
        /// </summary>
        NotIn = 11,
        
        /// <summary>
        /// R?ng (IS NULL)
        /// </summary>
        IsNull = 12,
        
        /// <summary>
        /// Không r?ng (IS NOT NULL)
        /// </summary>
        IsNotNull = 13
    }
}
