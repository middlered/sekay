// Sekai.Mysekai.RoadGraphicsBufferCache
namespace Sekai.Mysekai;

class RoadGraphicsBufferCache
{
    public RoadGraphicsBufferCache()
    {
        TailCall(System.Object..ctor);
    }

    public void Allocate(int instanceCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B13;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B23;
        if (x0 == 0) goto B6;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B10;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B10:
        if (x0 == 0) goto B12;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B12:

    B13:
        if (w20 == 0) goto B23;
        if (x8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<UnityEngine.GraphicsBuffer>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<UnityEngine.GraphicsBuffer>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<UnityEngine.GraphicsBuffer>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<UnityEngine.GraphicsBuffer>(/* … */);
        UnresolvedCall();

    B23:
        return;
    }

    public void Dispose()
    {
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B3;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B3:
        if (x0 == 0) goto B5;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B7:
        if (x0 == 0) goto B9;
        UnityEngine.GraphicsBuffer.Dispose(/* … */);

    B9:

    B10:
        return;
    }

    public void SetData(RoadNativeArrayCache array)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B9;
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GraphicsBuffer.SetData<__Il2CppFullySharedGenericStructType>);

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public void SetToMaterial(MaterialPropertyBlock m)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B19;
        UnityEngine.MaterialPropertyBlock.SetBuffer(/* … */);
        UnityEngine.MaterialPropertyBlock.SetBuffer(/* … */);
        UnityEngine.MaterialPropertyBlock.SetBuffer(/* … */);
        TailCall(UnityEngine.MaterialPropertyBlock.SetBuffer);

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public int get_AllocatedSize()
    {
        return Result();
    }

    public bool get_IsAllocate()
    {
        return Result();
    }

}
