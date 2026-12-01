// Sekai.ScreenLayerGachaSelect.BootData
namespace Sekai;

class ScreenLayerGachaSelect.BootData
{
    public BootData(object bootObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B9:
        return Result();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x19 == 0) goto B16;
        goto B15;

    B13:
        if (x19 == 0) goto B16;

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

}
