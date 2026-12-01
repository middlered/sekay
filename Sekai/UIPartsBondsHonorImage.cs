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
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B13:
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

    private IEnumerator LoadMedalAsync(int level, Action onCompleted)
    {
        // Generated implementations: 6, 388 bytes total.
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
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UIPartsBondsHonorImage.SetSlot(/* … */);
        UIPartsBondsHonorImage.SetScale(/* … */);
        if (x8 == 0) goto B37;
        UIPartsBondsHonorImage.KillIfLoading(/* … */);
        // cmp w20, #4
        // ccmp w20, #2, #4, ne
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B37:
        return;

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
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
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
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UIPartsBondsHonorImage.KillIfLoading(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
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
        if (x8 != 0) goto B87;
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
        if (x8 != 0) goto B87;
        goto B56;

    B46:
        if (x0 == 0) goto B56;
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B56;

    B87:

    B88:
        // cmp w24, w9
        if (ArmCondition.GE) goto B57;
        if (x0 == 0) goto B56;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B56;
        // cmp w24, w9
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Mask.graphic;
        if (x0 == 0) goto B56;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 != 0) goto B88;

    B56:
        UnresolvedCall();

    B57:
        if (x0 == 0) goto B56;
        _ = MasterBondsHonor.Rarity;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x21 == 0) goto B56;
        AtlasImage.set_SpriteName(/* … */);
        if (w9 == 0) goto B95;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B96;

    B93:
        if (x0 == 0) goto B56;
        TailCall(Sekai.UIPartsHonorMedal.SetSlot);

    B95:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B93;

    B96:
        return;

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
        UnresolvedCall();

    B17:
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        UIPartsHonorLevel.set_Color(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B45;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        UIPartsHonorLevel.set_Color(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;
        goto B45;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B30:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x19 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x19 == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B42:
        if (x0 == 0) goto B46;
        TailJumpIndirect(x2);

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;

    B45:
        return;

    B46:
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

    // Generated implementations without a unique parent method: 16.
}
