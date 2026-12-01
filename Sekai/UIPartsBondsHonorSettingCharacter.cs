// Sekai.UIPartsBondsHonorSettingCharacter
namespace Sekai;

class UIPartsBondsHonorSettingCharacter
{
    public UIPartsBondsHonorSettingCharacter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    private IEnumerator LoadAsync(int characterId1, int characterId2, HonorViewType viewType)
    {
        // Generated implementations: 8, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnClickCell()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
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
        if (x0 != 0) goto B6;
        goto B52;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        HonorUtility.GetSlotSize(/* … */);
        if (x0 == 0) goto B52;

    B6:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B52;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #2
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B52;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x0 == 0) goto B52;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x0 == 0) goto B52;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B52;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B52;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 != 0) goto B44;
        goto B52;

    B25:
        if (x0 == 0) goto B52;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x0 == 0) goto B52;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x0 == 0) goto B52;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B52;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x0 == 0) goto B52;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 != 0) goto B44;
        goto B52;

    B42:
        if (x0 == 0) goto B52;
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B52;

    B44:

    B45:
        // cmp w23, w9
        if (ArmCondition.GE) goto B53;
        if (x0 == 0) goto B52;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B52;
        // cmp w23, w9
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Mask.graphic;
        if (x0 == 0) goto B52;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B45;

    B52:
        UnresolvedCall();

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B52;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B57:
        UnresolvedCall();
    }

    public void Setup(int characterId1, int characterId2, HonorViewType viewType, HonorSlot honorSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsBondsHonorSettingCharacter.SetSlot(/* … */);
        UIPartsBondsHonorSettingCharacter.SetScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (x20 == 0) goto B18;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    public int get_CharacterId1()
    {
        return Result();
    }

    public int get_CharacterId2()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<UIPartsBondsHonorSettingCharacter> get_OnClick()
    {
        return Result();
    }

    public HonorViewType get_honorViewType()
    {
        return Result();
    }

    private void set_CharacterId1(int value)
    {
        return;
    }

    private void set_CharacterId2(int value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<UIPartsBondsHonorSettingCharacter> value)
    {
        TailCall(Unresolved);
    }

    private void set_honorViewType(HonorViewType value)
    {
        return;
    }

}
