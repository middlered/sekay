// Sekai.UIPartsHonorSettingWord
namespace Sekai;

class UIPartsHonorSettingWord
{
    public UIPartsHonorSettingWord(HonorUtility.HonorGroupData groupData)
    {
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        TailCall(Unresolved);
    }

    public void ChangeRarity(int rarity)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UIPartsHonorSettingWord.<LoadAsync>d__32>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
    }

    public void KillIfLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private IEnumerator LoadAsync()
    {
        // Generated implementations: 7, 920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UIPartsHonorSettingWord.<LoadAsync>d__32>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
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

    public void Release()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B12:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public void SetScale(UIPartsHonorImage.Size sizeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Component.transform;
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
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterBondsHonorWord bondsHonorWord, bool IsLock, HonorSlot honorSlot, int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsHonorSettingWord.SetSlot(/* … */);
        UIPartsHonorSettingWord.SetScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<UIPartsHonorSettingWord.<LoadAsync>d__32>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UIPartsHonorSettingWord.set_IsLock(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    public HonorUtility.HonorGroupData get_GroupData()
    {
        return Result();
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

    public Action<UIPartsHonorSettingWord> get_OnClick()
    {
        return Result();
    }

    private void set_GroupData(HonorUtility.HonorGroupData value)
    {
        TailCall(Unresolved);
    }

    private void set_IsLock(bool value)
    {
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B5;
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        goto B8;

    B5:
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);

    B8:
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<UIPartsHonorSettingWord> value)
    {
        TailCall(Unresolved);
    }

}
