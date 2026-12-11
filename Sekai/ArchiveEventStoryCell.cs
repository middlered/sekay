// Sekai.ArchiveEventStoryCell
namespace Sekai;

class ArchiveEventStoryCell
{
    public ArchiveEventStoryCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private bool CheckUnread()
    {
        // Generated implementations: 6, 664 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B103;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B10;
        goto B102;

    B9:
        CallIndirect(x8);
        if (w0 == 0) goto B102;

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B103;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B105;
        goto B103;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B103;

    B105:
        if (x9 == 0) goto B106;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B109;
        if (ArmCondition.NE) goto B20;

    B106:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B110;

    B23:
        if (w0 != 0) goto B108;
        if (x21 == 0) goto B103;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B47;
        goto B103;

    B108:
        if (x21 == 0) goto B103;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B114;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B115;
        goto B103;

    B109:
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B23;

    B110:
        if (x21 == 0) goto B103;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B66;
        goto B104;

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B103;

    B47:
        // cmp w11, w10
        if (ArmCondition.LO) goto B103;
        // cmp x9, x8
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B103;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B103;
        if (x0 == 0) goto B103;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x22 != 0) goto B123;
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B123:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B102;

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B104;

    B66:
        // cmp w11, w10
        if (ArmCondition.LO) goto B104;
        // cmp x9, x8
        if (ArmCondition.NE) goto B104;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B103;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x19 == 0) goto B103;
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B97;

    B75:
        if (x20 == 0) goto B103;
        if (w8 == 0) goto B133;
        if (x1 == 0) goto B134;

    B126:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B138;
        goto B137;

    B114:
        CallIndirect(x8);
        if (x0 == 0) goto B103;

    B115:
        if (x9 == 0) goto B119;

    B117:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B117;

    B119:
        UnresolvedCall();
        goto B120;

    B83:

    B120:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B130;
        if ((w8 & (1UL << 0)) != 0) goto B86;

    B93:
        UnresolvedCall();
        if (w8 != 0) goto B87;

    B94:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B88;
        goto B89;

    B130:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B93;

    B86:
        if (w8 == 0) goto B94;

    B87:
        if ((w8 & (1UL << 0)) != 0) goto B89;

    B88:
        UnresolvedCall();

    B89:
        if (w8 != 0) goto B122;
        UnresolvedCall();

    B122:
        CP.LogUtility.LogError(/* … */);
        goto B102;

    B96:
        CallIndirect(x8);
        if (w0 != 0) goto B75;

    B97:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B103;
        UserDataManager.GetArchiveEventEpisodeIdByStatus(/* … */);
        if (x19 == 0) goto B103;
        UnresolvedCall();
        if (x20 == 0) goto B103;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B137;
        StoryViewUtility.HasUnreadPairEpisode(/* … */);
        goto B102;

    B133:
        UnresolvedCall();
        if (x1 != 0) goto B126;

    B134:
        if (w9 != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B138;

    B137:

    B102:
        return Result();

    B138:
        TailCall(Sekai.StoryViewUtility.HasUnreadPairEpisode);

    B103:
        UnresolvedCall();

    B104:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

    public void FocusCell()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        DG.Tweening.TweenExtensions.Complete(/* … */);
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B9:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(IStorySelectCellData viewData, bool hasRead)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B32;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        UnresolvedCall();
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B44;
        UI.UITextureLoader.Load(/* … */);

    B32:
        ArchiveEventStoryCell.SetupBannerLabel(/* … */);
        if (w21 == 0) goto B34;
        ArchiveEventStoryCell.CheckUnread(/* … */);
        goto B35;

    B34:

    B35:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B44;

    B42:
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ArchiveEventStoryCell.SetupCompleteReadBadge);

    B43:
        CallIndirect(x8);
        if (x0 != 0) goto B42;

    B44:
        UnresolvedCall();
    }

    private void SetupBadge(bool hasRead)
    {
        if (w1 == 0) goto B2;
        ArchiveEventStoryCell.CheckUnread(/* … */);
        goto B3;

    B2:

    B3:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    private void SetupBannerLabel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        StoryUtility.GetKeyStoryLabelName(/* … */);
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B17;
        goto B18;

    B16:
        CallIndirect(x8);
        if (w0 == 0) goto B18;

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B18:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        if (x0 == 0) goto B25;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private void SetupCompleteReadBadge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B51;
        goto B50;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B50;

    B51:
        if (x9 == 0) goto B52;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B12;

    B52:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B25;

    B15:
        if (w0 != 0) goto B23;
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B33;
        goto B50;

    B23:
        goto B48;

    B53:
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B15;

    B25:
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B50;

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B50;

    B33:
        // cmp w11, w10
        if (ArmCondition.LO) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B46;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B50;

    B42:
        // cmp w11, w10
        if (ArmCondition.LO) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        StoryViewUtility.IsEventStoryComplete(/* … */);
        goto B47;

    B45:

    B46:
        CallIndirect(x8);
        StoryViewUtility.IsUnitStoryComplete(/* … */);

    B47:

    B48:
        if (x0 == 0) goto B50;
        TailCall(UnityEngine.GameObject.SetActive);

    B50:
        UnresolvedCall();
    }

    private void SetupInHoldingObj(bool inHolding)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void UnFocusCell()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        DG.Tweening.TweenExtensions.Complete(/* … */);
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B9:
        UnresolvedCall();
    }

    public IStorySelectCellData get_Data()
    {
        return Result();
    }

    public bool get_EnableButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Data(IStorySelectCellData value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableButton(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

}
