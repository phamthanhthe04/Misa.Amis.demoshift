using System;

namespace MISA.AMIS.SX.Core.Common
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class ColumnAttribute : Attribute
    {
        public string Name { get; }
        public bool Searchable { get; set; } = false;
        public bool Sortable { get; set; } = false;

        public ColumnAttribute(string name)
        {
            Name = name;
        }
    }
}
