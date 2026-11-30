// Sekai.Mysekai.RoadNativeArrayCache
namespace Sekai.Mysekai;

class RoadNativeArrayCache
{
    public RoadNativeArrayCache()
    {
        TailCall(System.Object..ctor);
    }

    public void Allocate(int roadCellCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Max(/* … */);
        if (w8 == 0) goto B8;
        // cmp w20, w8
        if (ArmCondition.LE) goto B10;
        UnityEngine.Rendering.ArrayExtensions.ResizeArray<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Rendering.ArrayExtensions.ResizeArray<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Rendering.ArrayExtensions.ResizeArray<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Rendering.ArrayExtensions.ResizeArray<__Il2CppFullySharedGenericStructType>(/* … */);
        goto B9;

    B8:
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>>(/* … */);

    B9:

    B10:

    B11:
        return;
    }

    public void CopyFromRoad(int roadCellIndex, RoadCell cell, int materialIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B10;
        // cmp w8, w22
        if (ArmCondition.LE) goto B35;
        if (x21 == 0) goto B30;
        _ = Mysekai.RoadCell.IsConnectXPlus;
        // cmp w0, #0
        _ = Mysekai.RoadCell.IsConnectXMinus;
        // cmp w0, #0
        _ = Mysekai.RoadCell.IsConnectYPlus;
        // cmp w0, #0
        _ = Mysekai.RoadCell.IsConnectYMinus;
        // cmp w0, #0
        Unity.Mathematics.float4.op_Implicit(/* … */);
        Mysekai.RoadCell.GetAlphaTilingOffset(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        Mysekai.RoadCell.IsAlphaClipOn(/* … */);
        // cmp w0, #0

    B35:
        return;

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B30:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);

    B4:
        return;
    }

    public int get_ArraySize()
    {
        return Result();
    }

}
