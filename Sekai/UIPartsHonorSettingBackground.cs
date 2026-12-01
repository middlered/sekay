// Sekai.UIPartsHonorSettingBackground
namespace Sekai;

class UIPartsHonorSettingBackground
{
    public UIPartsHonorSettingBackground()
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

    private IEnumerator LoadAsync()
    {
        // Generated implementations: 7, 1696 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Setup(MasterHonorBackground honorBackground, bool isLock, HonorSlot honorSlot)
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
