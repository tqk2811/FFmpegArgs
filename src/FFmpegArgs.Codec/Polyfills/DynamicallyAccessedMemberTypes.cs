#if !NET5_0_OR_GREATER
namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// The value used here, with the number it has in .NET 5 and newer.
    /// </summary>
    [Flags]
    internal enum DynamicallyAccessedMemberTypes
    {
        PublicFields = 0x0020,
    }
}
#endif
