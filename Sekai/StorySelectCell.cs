// Sekai.StorySelectCell
namespace Sekai;

class StorySelectCell
{
    public StorySelectCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnClickInformation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B33;
        if (x21 == 0) goto B33;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B15;
        goto B33;

    B14:
        CallIndirect(x8);
        if (x8 == 0) goto B33;

    B15:
        if (x22 == 0) goto B33;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B23;
        goto B33;

    B22:
        CallIndirect(x8);
        if (x8 == 0) goto B33;

    B23:
        if (x23 == 0) goto B33;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B31;
        goto B33;

    B30:
        CallIndirect(x8);
        if (x8 == 0) goto B33;

    B31:
        if (x20 == 0) goto B33;
        EpisodeCharacterDialog.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B33:
        UnresolvedCall();
    }

    protected void SetActiveSkipRibbon(bool showsSkipRibbon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterConfigToBoolean(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected virtual void SetEpisodeNoLabel(StorySelectCell.ViewData viewData)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B6;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    public virtual void Setup(StorySelectCell.ViewData viewData, TweenRotation newIconMaster)
    {
        // Generated implementations: 1, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B79;
        if (x24 == 0) goto B79;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B15;
        goto B79;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        CallIndirect(x8);
        if (x23 == 0) goto B79;

    B15:
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B79;
        // cmp w9, #2
        if (ArmCondition.NE) goto B25;
        if (x8 == 0) goto B79;
        if (x24 == 0) goto B79;
        if (x9 == 0) goto B33;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B22;
        goto B33;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleNames.GetStoryEpisodeImageName(/* … */);
        if (x8 == 0) goto B79;
        if (x24 == 0) goto B79;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B36;
        goto B79;

    B35:
        CallIndirect(x8);
        if (x22 == 0) goto B79;

    B36:
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B79;
        if (x22 == 0) goto B79;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        ReleaseConditionUtility.IsClear(/* … */);
        if (x8 == 0) goto B79;
        if (x21 == 0) goto B79;
        // cmp w8, #2
        if (ArmCondition.LO) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        ReleaseConditionUtility.IsClear(/* … */);

    B51:
        if (x8 == 0) goto B79;
        if (x21 == 0) goto B79;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B60;
        goto B79;

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B79;

    B60:
        // cmp w8, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B68;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B69;

    B68:
        goto B77;

    B69:
        if (x8 == 0) goto B79;
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        CallIndirect(x8);
        if (w21 != 0) goto B79;

    B76:

    B77:
        TailCall(Sekai.StorySelectCell.SetActiveSkipRibbon);

    B78:
        CallIndirect(x8);
        if (w21 == 0) goto B76;

    B79:
        UnresolvedCall();
    }

    public StorySelectCell.ViewData get_Data()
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

    public bool get_IsNew()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<StorySelectCell.ViewData> get_OnClickCell()
    {
        return Result();
    }

    public void set_IsLock(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsNew(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickCell(Action<StorySelectCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
