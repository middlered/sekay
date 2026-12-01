// Sekai.SoundManager.AcbDataMemoryContainer
namespace Sekai;

class SoundManager.AcbDataMemoryContainer
{
    public AcbDataMemoryContainer(byte[] data)
    {
        CallConstructor<System.Object>(/* … */);
        System.Runtime.InteropServices.GCHandle.Alloc(/* … */);
        return Result();
    }

    public void Destroy()
    {
        TailCall(System.Runtime.InteropServices.GCHandle.Free);
    }

    public void PinnedMemory(byte[] data)
    {
        System.Runtime.InteropServices.GCHandle.Alloc(/* … */);
        return;
    }

    public byte[] get_Data()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.Runtime.InteropServices.GCHandle.IsAllocated;
        if (w0 == 0) goto B8;
        _ = System.Runtime.InteropServices.GCHandle.Target;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B6;

    B5:
        return Result();

    B8:
        return Result();

    B6:
        UnresolvedCall();
    }

}
