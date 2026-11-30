// Sekai.Mysekai.SitePresetData
namespace Sekai.Mysekai;

class SitePresetData
{
    public SitePresetData(int groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B8;

    B6:
        UnresolvedCall();

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;

    B8:
        if (x1 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.NE) goto B7;
        if (x0 != 0) goto B6;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public int get_PresetGroupId()
    {
        return Result();
    }

    public List<UserMysekaiSiteHousingPresetSlot> get_SlotDataList()
    {
        return Result();
    }

}
