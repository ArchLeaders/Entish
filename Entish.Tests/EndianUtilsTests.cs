using System.Numerics;

namespace Entish.Tests;

public class EndianUtilsTests
{
    [Fact]
    public void ShouldSwap_BigEndianOnLittleEndian_ShouldBeTrue()
    {
        // If LE was read, the file is BE
        BitConverter.IsLittleEndian.ShouldBeTrue();
        EndianUtils.ShouldSwap(Endianness.Little).ShouldBe(true);
    }
    
    [Fact]
    public void ShouldSwap_LittleEndianOnLittleEndian_ShouldBeFalse()
    {
        // If BE was read, the file is LE
        BitConverter.IsLittleEndian.ShouldBeTrue();
        EndianUtils.ShouldSwap(Endianness.Big).ShouldBe(false);
    }
    
    [Theory]
    [InlineData(0xFF010000, 0xFF000001)]
    [InlineData(0xFFAABBCC, 0xFFCCBBAA)]
    public void Swap_HighU24_ShouldBeResult(uint u24, uint result)
    {
        EndianUtils.SwapHighU24(u24).ShouldBe(result);
    }
    
    [Theory]
    [InlineData(0x010000FF, 0x000001FF)]
    [InlineData(0xAABBCCFF, 0xCCBBAAFF)]
    public void Swap_LowU24_ShouldBeResult(uint u24, uint result)
    {
        EndianUtils.SwapLowU24(u24).ShouldBe(result);
    }
}