// Sekai.Mysekai.BitUtility
namespace Sekai.Mysekai;

class BitUtility
{
    public BitUtility()
    {
        TailCall(System.Object..ctor);
    }

    bool Sekai_Mysekai_BitUtility__HasAnyFlag___Il2CppFullySharedGenericStructType_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericStructType_o value, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericStructType_o flag, const MethodInfo_4565FA4* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Convert.ToInt32(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Convert.ToInt32(/* … */);
        // tst w0, w22
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    bool Sekai_Mysekai_BitUtility__HasAnyFlag___Il2CppFullySharedGenericStructType_ (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericStructType_o value, const MethodInfo_4565EB8* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Convert.ToInt32(/* … */);
        // cmp w0, #0
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool HasFlag<T>(T value, T flag)
    {
        if (x8 != 0) goto B8;
        UnresolvedCall();
        if (x8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Convert.ToInt32(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Convert.ToInt32(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

}
