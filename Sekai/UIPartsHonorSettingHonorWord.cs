// Sekai.UIPartsHonorSettingHonorWord
namespace Sekai;

class UIPartsHonorSettingHonorWord
{
    public UIPartsHonorSettingHonorWord()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>..ctor);
    }

    protected override void ApplyLockColorToContent(bool isLock)
    {
        if (w1 == 0) goto B2;
        goto B3;

    B2:

    B3:
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void ChangeRarity(int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>.StartLoad);
    }

    private IEnumerator LoadAsync()
    {
        // Generated implementations: 7, 1428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Setup(MasterHonorWord honorWord, bool isLock, HonorSlot honorSlot, int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UIPartsHonorSettingCellBase<object>.StartLoad(/* … */);
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>.SetupCommon);

    B6:
        UnresolvedCall();
    }

    protected override void ShowReleaseInfoDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
