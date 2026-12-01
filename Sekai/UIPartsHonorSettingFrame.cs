// Sekai.UIPartsHonorSettingFrame
namespace Sekai;

class UIPartsHonorSettingFrame
{
    public UIPartsHonorSettingFrame()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B9:
        if (x8 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        if (w8 == 0) goto B9;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UserDataManager.GetBondHonor(/* … */);
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B17;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B17:
        UnresolvedCall();
    }

    public void SetScale(UIPartsHonorImage.Size sizeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        HonorUtility.GetScaleFactorValue(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

    public void SetSlot(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        HonorUtility.GetSlotSize(/* … */);
        if (x21 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        HonorUtility.GetSlotSize(/* … */);
        if (x21 == 0) goto B9;

    B6:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterBondsHonor.Rarity;
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B9:
        UnresolvedCall();
    }

    public void Setup(MasterBondsHonor bondsHonor, bool isLock, HonorSlot honorSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UIPartsHonorSettingFrame.SetSlot(/* … */);
        UIPartsHonorSettingFrame.SetScale(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UIPartsHonorSettingFrame.set_IsLock(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x21 == 0) goto B14;
        goto B12;

    B10:
        if (x21 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<UIPartsHonorSettingFrame> get_OnClick()
    {
        return Result();
    }

    private void set_IsLock(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B4;
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B8;
        goto B7;

    B4:
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B8;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<UIPartsHonorSettingFrame> value)
    {
        TailCall(Unresolved);
    }

}
