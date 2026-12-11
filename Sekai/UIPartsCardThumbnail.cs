// Sekai.UIPartsCardThumbnail
namespace Sekai;

class UIPartsCardThumbnail
{
    public UIPartsCardThumbnail()
    {
        TailCall(Sekai.UIPartsThumbnail..ctor);
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B7;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B16:
        if (x8 != 0) goto B22;
        goto B19;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B11:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B22;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w9 == 0) goto B31;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B24:
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B32;
        if (x19 != 0) goto B33;
        goto B34;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B29:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B23;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B9:
        return;

    B32:
        UnresolvedCall();
        if (x19 == 0) goto B34;

    B33:
        // cmp x8, x1
        if (ArmCondition.NE) goto B35;

    B34:
        TailCall(Sekai.UI.CustomUIParticle.SetCullingRectInChildren);

    B13:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public void DisableButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    protected void OnLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<ScreenLayerCardDetail.DataShip>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        return;

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private void RefreshMemorialEffectScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Transform.set_localScale);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void RefreshParamText(string value)
    {
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    public void RefreshRarity(bool isSpecialTrainig)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsCardInfoView.RefreshRarity);

    B4:
        UnresolvedCall();
    }

    public void SetActiveAttribute(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveAttribute);

    B5:
        UnresolvedCall();
    }

    public void SetActiveCostume(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveCostume);

    B5:
        UnresolvedCall();
    }

    public void SetActiveLvParam(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B5:
        UnresolvedCall();
    }

    public void SetActiveMasterLv(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveMasterLv);

    B5:
        UnresolvedCall();
    }

    public void SetActiveParamText(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B5:
        UnresolvedCall();
    }

    public void SetActiveRarity(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveRarity);

    B5:
        UnresolvedCall();
    }

    public void SetEnableLongPress(bool isEnable)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetMemorialEffect(bool isMemorial)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B9;
        TailCall(Sekai.UIPartsCardThumbnail.RefreshMemorialEffectScale);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetReferenceTween(UIPartsMasterLevel master)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsMasterLevel.SetReferenceTween);

    B3:
        UnresolvedCall();
    }

    public void SetTraining(bool training)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x8 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        // cmp w20, #0
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x7);

    B8:
        UnresolvedCall();
    }

    public void SetWaitingRoomResourceDisplay(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        _ = CardViewDataBase.IsOnlyAfterTraining;
        if (x19 == 0) goto B23;
        // cmp w0, #0
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B28:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        goto B34;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B32:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B34:
        if (x0 == 0) goto B23;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x0 == 0) goto B23;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        if (x0 == 0) goto B23;
        UIPartsCardInfoView.SetActiveCostume(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B17;

    B17:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B21:
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        UnresolvedCall();
    }

    public virtual void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if (x1 == 0) goto B2;
        _ = CardViewDataBase.FileSuffixName;
        TailJumpIndirect(x9);

    B2:
        UnresolvedCall();
    }

    public virtual void Setup(CardThumbnailViewDataBase data, bool afterSpecialTraining, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress, Action<AssetManager.BundleElement> onSuccessLoadThumbnail, Action<AssetManager.BundleElement> onErrorLoadThumbnail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B5;
        // cmp w25, #0
        TailJumpIndirect(x9);

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Setup(CardThumbnailViewDataBase data, string imageSuffix, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress, Action<AssetManager.BundleElement> onSuccessLoadThumbnail, Action<AssetManager.BundleElement> onErrorLoadThumbnail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.String.Concat(/* … */);
        CallIndirect(x9);
        UIPartsCardThumbnail.SetupParamaters(/* … */);
        if (x22 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UIPartsCardInfoView.RefreshRarity(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B21;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B21;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        goto B33;

    B32:

    B33:
        TailCall(Sekai.UIPartsCardThumbnail.SetMemorialEffect);

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Setup(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        TailJumpIndirect(x5);
    }

    public void SetupNewDisplay(TweenBase newReferenceTween, bool newFlag = false)
    {
        if (x0 == 0) goto B4;
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    protected void SetupParamaters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.LE) goto B39;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B13;
        // cmp w9, #4
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B31;
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B31;
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        goto B46;

    B39:
        if (w9 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B31;
        goto B48;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B31;
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B31;
        goto B48;

    B13:
        if (x20 == 0) goto B31;
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B31;
        Extensions.FloatExtensions.RoundedToDecimalPlaces(/* … */);
        System.Text.StringBuilder.Append(/* … */);

    B46:
        System.Text.StringBuilder.Append(/* … */);
        goto B49;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B31;
        System.Text.StringBuilder.Append(/* … */);
        if (x8 == 0) goto B31;

    B48:
        System.Text.StringBuilder.Append(/* … */);

    B49:
        if (x8 == 0) goto B31;

    B29:
        CallIndirect(x9);
        if (x21 == 0) goto B31;
        TailCall(Sekai.UIPartsCardInfoView.Refresh);

    B11:
        if (x20 != 0) goto B29;

    B31:
        UnresolvedCall();
    }

    public void SetupTween()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsMasterLevel.SetupTween);

    B3:
        UnresolvedCall();
    }

    protected bool ShouldShowMemorialEffect(bool isAfterTrainingIllust)
    {
        if (w1 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.CardViewDataBase.get_ShouldPlayMemorialAnimation);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public virtual void Unload()
    {
        return;
    }

    public UIPartsCardInfoView get_CardInfoView()
    {
        return Result();
    }

    public bool get_Interactable()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsCheck()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    public GameObject get_NewDisplay()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_gameObject);

    B5:
        UnresolvedCall();
    }

    public bool get_VisibleNew()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public void set_Interactable(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void set_IsCheck(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void set_VisibleNew(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
