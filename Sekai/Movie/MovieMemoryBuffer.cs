// Sekai.Movie.MovieMemoryBuffer
namespace Sekai.Movie;

class MovieMemoryBuffer
{
    public MovieMemoryBuffer(long size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        // cmp x19, #0
        if (ArmCondition.LE) goto B6;
        CallConstructor<System.IntPtr>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Runtime.InteropServices.Marshal.AllocHGlobal(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Free()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.IntPtr.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        System.IntPtr.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Runtime.InteropServices.Marshal.FreeHGlobal(/* … */);
        return;
    }

    public void Write(long offset, byte[] bytes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.IntPtr.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        if ((x20 & (1UL << 63)) != 0) goto B9;
        if (x19 == 0) goto B11;
        // cmp x9, x8
        if (ArmCondition.GT) goto B9;
        System.IntPtr.ToInt64(/* … */);
        CallConstructor<System.IntPtr>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Runtime.InteropServices.Marshal.Copy(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ObjectDisposedException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public IntPtr get_Pointer()
    {
        return Result();
    }

    public long get_Size()
    {
        return Result();
    }

    private void set_Pointer(IntPtr value)
    {
        return;
    }

}
