// Sekai.UIPartsBondsHonorImage
namespace Sekai;

class UIPartsBondsHonorImage
{
    public UIPartsBondsHonorImage()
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

    private IEnumerator LoadAsync(MasterBondsHonor masterHonor, int level, bool inverse, HonorViewType viewType, bool emitEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadAsync(MasterBondsHonor masterHonor, int wordId, int level, bool inverse, HonorViewType viewType, bool emitEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh(MasterBondsHonor master, HonorViewType viewType, int wordId, int level, HonorSlot slotType, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UIPartsBondsHonorImage.SetSlot(/* … */);
        UIPartsBondsHonorImage.SetScale(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B33:
        UnresolvedCall();
        // cmp w19, #4
        // ccmp w19, #2, #4, ne
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;

    B16:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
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

    public void SetActive(bool acitve)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetLeftImageSize(Vector2 sizeDelta)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B5;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.GetSlotSize(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #2
        if (ArmCondition.NE) goto B46;
        if (x0 == 0) goto B56;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B48;
        goto B56;

    B27:
        if (x0 == 0) goto B56;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        if (x0 == 0) goto B56;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B48;
        goto B56;

    B46:
        if (x0 == 0) goto B56;
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B56;

    B48:

    B49:
        // cmp w23, w9
        if (ArmCondition.GE) goto B57;
        if (x0 == 0) goto B56;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B56;
        // cmp w23, w9
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Mask.graphic;
        if (x0 == 0) goto B56;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B49;

    B56:
        UnresolvedCall();

    B57:
        if (x0 == 0) goto B56;
        _ = MasterBondsHonor.Rarity;
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B56;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B62:
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        TailCall(UnityEngine.Behaviour.get_enabled);
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsLoading()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterBondsHonor get_MasterData()
    {
        return Result();
    }

    public GameObject get_Obj()
    {
        TailCall(UnityEngine.Component.get_gameObject);
    }

    public Vector2 get_SizeDelta()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B5:
        UnresolvedCall();
    }

    public HonorType get_Type()
    {
        return Result();
    }

    public HonorViewType get_ViewType()
    {
        return Result();
    }

    public int get_WordId()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        goto B20;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;

    B20:
        TailCall(Sekai.UIPartsHonorLevel.set_Color);

    B14:
        UnresolvedCall();
    }

    private void set_MasterData(MasterBondsHonor value)
    {
        TailCall(Unresolved);
    }

    private void set_ViewType(HonorViewType value)
    {
        return;
    }

    private void set_WordId(int value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 15.
}
