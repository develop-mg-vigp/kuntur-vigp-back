using System;

namespace WSPlataforma.Util.Attributes
{
    // Decorador
    [AttributeUsage(AttributeTargets.Method)]
    public class EncryptApiAttribute : Attribute
    {
        public EncryptApiAttribute() { }
    }
}
