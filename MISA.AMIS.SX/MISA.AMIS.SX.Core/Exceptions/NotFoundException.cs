using System;

namespace MISA.AMIS.SX.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string? message = null) : base(message ?? "Entity not found") { }
    }
}