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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.Max(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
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
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        // cmp w8, w22
        if (ArmCondition.LE) goto B50;
        if (x20 == 0) goto B30;
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #0
        Unity.Mathematics.float4.op_Implicit(/* … */);
        Mysekai.RoadCell.GetAlphaTilingOffset(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        // cmp w19, #3
        if (ArmCondition.HI) goto B48;
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B40;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B40:
        UnresolvedCall();
        goto B38;

    B48:

    B49:
        // cmp w10, #0

    B50:
        return;

    B30:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;

    B4:
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B8:
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose(/* … */);
        return;
    }

    public int get_ArraySize()
    {
        return Result();
    }

}
