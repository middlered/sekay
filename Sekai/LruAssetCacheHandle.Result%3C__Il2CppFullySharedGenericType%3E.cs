// Sekai.LruAssetCacheHandle.Result<__Il2CppFullySharedGenericType>
namespace Sekai;

class LruAssetCacheHandle.Result<__Il2CppFullySharedGenericType>
{
    public Result(TAsset loadedObjectWhenSucceeded, bool isError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B6;

    B5:

    B6:
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        return Result();

    B12:
        UnresolvedCall();
    }

    bool Sekai_LruAssetCacheHandle_Result___Il2CppFullySharedGenericType___Equals (Sekai_LruAssetCacheHandle_Result_TAsset__o __this, Il2CppObject* obj, const MethodInfo_1F418B8* method) // Native signature
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (x21 != 0) goto B9;
        goto B10;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x21 == 0) goto B10;

    B9:
        // cmp x8, x0
        if (ArmCondition.EQ) goto B12;

    B10:
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;

    B11:
        return Result();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B14:
        // cmp x8, x9
        if (ArmCondition.NE) goto B21;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        LruAssetCacheHandle.Result<__Il2CppFullySharedGenericType>.Equals(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B11;

    B18:
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B20:
        UnresolvedCall();
        // cmp x8, x9
        if (ArmCondition.EQ) goto B15;

    B21:
        UnresolvedCall();
    }

    bool Sekai_LruAssetCacheHandle_Result___Il2CppFullySharedGenericType___Equals (Sekai_LruAssetCacheHandle_Result_TAsset__o __this, Sekai_LruAssetCacheHandle_Result_TAsset__o other, const MethodInfo_1F415F0* method) // Native signature
    {
        if ((w9 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B4;

    B2:
        goto B5;

    B3:
        if ((w9 & (1UL << 0)) != 0) goto B2;

    B4:
        UnresolvedCall();

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 31)) != 0) goto B16;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 31)) != 0) goto B20;

    B20:
        CallIndirect(x8);
        if (w8 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w21, w8
        // cmp x9, x8
        if (ArmCondition.NE) goto B28;

    B26:
        return Result();

    B27:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B26;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 31)) != 0) goto B14;

    B14:
        CallIndirect(x8);
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        System.Boolean.GetHashCode(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

}
