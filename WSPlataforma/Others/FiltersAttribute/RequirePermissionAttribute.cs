using System;

namespace WSPlataforma.Others.FiltersAttribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public sealed class RequirePermissionAttribute : Attribute
    {
        public RequirePermissionAttribute(string permissionCode)
        {
            PermissionCode = permissionCode;
        }

        public string PermissionCode { get; private set; }
    }
}
