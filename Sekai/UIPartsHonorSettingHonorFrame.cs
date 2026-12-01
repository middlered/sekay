// Sekai.UIPartsHonorSettingHonorFrame
namespace Sekai;

class UIPartsHonorSettingHonorFrame
{
    public UIPartsHonorSettingHonorFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>..ctor);
    }

    public override void SetScale(UIPartsHonorImage.Size sizeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        HonorUtility.GetScaleFactorValue(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

    public override void SetSlot(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        HonorUtility.GetSlotSize(/* … */);
        if (x21 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        HonorUtility.GetSlotSize(/* … */);
        if (x21 == 0) goto B8;

    B6:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UIPartsHonorSettingHonorFrame.Rarity;
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterHonor honor, UserHonor userHonor, bool isLock, HonorSlot honorSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>.SetupCommon);
    }

    protected override void ShowReleaseInfoDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B8;

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B10:
        UnresolvedCall();
    }

    public HonorRarity get_Rarity()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<UIPartsHonorSettingHonorFrame.<>c__DisplayClass3_0>(/* … */);
        if (x0 == 0) goto B19;
        _ = MasterHonor.Rarity;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B19;
        _ = MasterHonor.Rarity;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B8:
        if (x8 == 0) goto B11;
        if (x20 != 0) goto B12;
        goto B19;

    B11:
        if (x20 == 0) goto B19;

    B12:
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B18;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B19;

    B18:
        _ = MasterHonorLevel.HonorRarity;
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

}
