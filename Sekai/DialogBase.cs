// Sekai.DialogBase
namespace Sekai;

class DialogBase
{
    public DialogBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void AttachCloseExternalListener()
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        TailCall(Sekai.DialogBase.AwakeProcess);
    }

    private void AwakeProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        DialogBase.SetupBackgroundGrayoutCover(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
    }

    public void ChangeWindowSize(float width, float height, float messageLabelY, float buttonPositionY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public virtual void Close()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void CloseAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ColorFader.Play);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void CloseAnimationNotMyselfDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.Log(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B15;
        TailCall(Sekai.ColorFader.Play);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public virtual void CloseKeepObject()
    {
        CallIndirect(x9);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Destroy()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        DialogBase.ExitProcess(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B15;
        TailCall(UnityEngine.Object.Destroy);

    B6:
        DialogBase.ExitProcess(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        return;

    B15:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
    }

    public void DestroyCover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected void DestroyMyself()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        DialogBase.ExitProcess(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B7;
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void DisableAllColliders()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void DisableCloseExternalOnly()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ExecuteBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

    private void ExitProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);

    B8:
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    private bool IfNeedCloseExternal()
    {
        // cmp w19, #3
        if (ArmCondition.NE) goto B2;
        CallIndirect(x9);

    B2:
        // cmp w19, #3
        return Result();
    }

    public void Initialize(DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        DialogBase.SetupDialogSize(/* … */);
        DialogBase.SetActiveBackground(/* … */);
        TailCall(Sekai.DialogBase.SetCloseExternal);
    }

    public void Initialize(string titleKey, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B13:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomText.SetWordingText(/* … */);

    B10:
        DialogBase.SetupDialogSize(/* … */);
        DialogBase.SetActiveBackground(/* … */);
        TailCall(Sekai.DialogBase.SetCloseExternal);

    B11:
        UnresolvedCall();
    }

    protected virtual void InitializeAnimation()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localScale);

    B5:
        UnresolvedCall();
    }

    protected virtual void OnCloseExternal()
    {
        return;
    }

    protected virtual void OnClosed()
    {
        return;
    }

    protected virtual void OnFinishCloseAnimationCallback()
    {
        TailCall(CP.SystemUtility.SafeCallback);
    }

    protected virtual void OnFinishOpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerObject(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x20 == 0) goto B25;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.EnableTapScreenForce(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        return;

    B22:
        UnresolvedCall();
        goto B47;

    B23:
        UnresolvedCall();
        goto B47;

    B24:
        UnresolvedCall();
        goto B47;

    B25:
        UnresolvedCall();
        goto B47;

    B26:
        UnresolvedCall();
        goto B47;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        TailCall(CP.LogUtility.LogException);

    B46:
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void OnFinishOpenAnimationCallback()
    {
        TailCall(CP.SystemUtility.SafeCallback);
    }

    protected virtual void OnHardwareBackKeyProcess()
    {
        return;
    }

    public virtual void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DialogBase.OpenPreprocess(/* … */);
        CallIndirect(x9);
        // cmp w8, #8
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    protected virtual void OpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ColorFader.Play);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public virtual void OpenFromChain()
    {
        TailJumpIndirect(x2);
    }

    protected void OpenPreprocess()
    {
        DialogBase.SyncLayerParentObject(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        DialogBase.SetActiveBackground(/* … */);
        DialogBase.SetupTab(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected void SetActiveBackground(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetCloseExternal(bool allowCloseExternal)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B28:
        if (w9 == 0) goto B31;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B26;

    B8:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B26;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B12:
        if (x0 == 0) goto B27;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w9 != 0) goto B29;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B19:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B24:
        if (x0 == 0) goto B27;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    protected void SetupBackgroundGrayoutCover()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B16;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B7:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B9:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B17;
        TailCall(Sekai.UIPartsFillCover.set_FillColor);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupDialogSize(DialogSize dialogSize)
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
        // cmp w19, #3
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B8:
        if (w8 == 0) goto B28;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B31;

    B18:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B20:
        if (w8 == 0) goto B35;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B31:
        if (x21 == 0) goto B37;
        DialogSetting.SetSize(/* … */);
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B37:
        UnresolvedCall();
    }

    private void SetupTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x19 == 0) goto B8;
        UIPartsDialogTabGroup.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    protected void SleepMyself()
    {
        DialogBase.ExitProcess(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected void SyncLayerParentObject()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.parent;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        _ = UnityEngine.GameObject.layer;
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B4:
        UnresolvedCall();
    }

    protected void ToFront()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B2:
        UnresolvedCall();
    }

    protected virtual void Update()
    {
        return;
    }

    public void Wakeup()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.DialogBase.AwakeProcess);

    B2:
        UnresolvedCall();
    }

    public void add_OnClose(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnOpen(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnOpenPreprocess(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public DialogState get_CurrentState()
    {
        return Result();
    }

    public virtual bool get_EnableBlur()
    {
        return Result();
    }

    public DialogHeader get_Header()
    {
        return Result();
    }

    public bool get_IsChain()
    {
        return Result();
    }

    public GameObject get_WindowRoot()
    {
        return Result();
    }

    public void remove_OnClose(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnOpen(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnOpenPreprocess(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void set_IsChain(bool value)
    {
        return;
    }

}
