// Sekai.CustomProfile.HonorData
namespace Sekai.CustomProfile;

class HonorData
{
    public HonorData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public HonorData(HonorContentView content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B13;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B16;

    B11:

    B16:
        CallIndirect(x8);
        _ = HonorCustomize.HasBackground;
        if (w0 == 0) goto B18;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B18:
        _ = HonorCustomize.HasWord;
        if (w0 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B20:
        return Result();

    B13:
        UnresolvedCall();
    }

}
