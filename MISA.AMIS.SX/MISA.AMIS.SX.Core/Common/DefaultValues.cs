using System;

namespace MISA.AMIS.SX.Core.Common
{
    /// <summary>
    /// Các giá tr? m?c ??nh cho development/testing
    /// </summary>
    public static class DefaultValues
    {
        /// <summary>
        /// Tenant m?c ??nh: Công ty C? ph?n MISA
        /// </summary>
        public static class Tenant
        {
            public static readonly Guid Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
            public const string Code = "MISA";
            public const string Name = "Công ty Cổ phần MISA";
        }

        /// <summary>
        /// User m?c ??nh: Ph?m Th?
        /// </summary>
        public static class User
        {
            public static readonly Guid Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
            public const string Username = "phamthe";
            public const string FullName = "Phạm Thế";
            public const string Email = "phamthe@misa.vn";
        }
    }
}
