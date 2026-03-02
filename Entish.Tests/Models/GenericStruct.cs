using Entish.Attributes;

namespace Entish.Tests.Models;

[Swappable]
public partial struct GenericStruct<T> where T : unmanaged, ISwappable<T>
{
    public uint A;
    public T Generic;
}