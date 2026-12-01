// Sekai.UIPartsHonorSettingCellBase<object>
namespace Sekai;

class UIPartsHonorSettingCellBase<object>
{
    protected UIPartsHonorSettingCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void ApplyLockColorToContent(bool isLock)
    {
        return;
    }

    protected void FinishLoad()
    {
        TailCall(Unresolved);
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

    private void OnClickCell()
    {
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        if (x21 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void Release()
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
        if (x0 == 0) goto B11;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B10;
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public virtual void SetScale(UIPartsHonorImage.Size sizeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        HonorUtility.GetScaleFactorValue(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        UnresolvedCall();
    }

    public virtual void SetSlot(HonorSlot slotType)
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

    protected void SetupCommon(bool isLock, HonorSlot honorSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B9;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UIPartsHonorSettingCellBase<object>.set_IsLock(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    protected void StartLoad(IEnumerator load)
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
        if (x0 == 0) goto B10;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B10:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public Action<T> get_OnClick()
    {
        return Result();
    }

    private void set_IsLock(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B9;
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B12;
        CallIndirect(x9);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B12;
        goto B11;

    B9:
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B12;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B12;

    B11:
        CallIndirect(x9);
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_OnClick(Action<T> value)
    {
        TailCall(Unresolved);
    }

}
