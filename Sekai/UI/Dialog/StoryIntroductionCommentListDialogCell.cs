// Sekai.UI.Dialog.StoryIntroductionCommentListDialogCell
namespace Sekai.UI.Dialog;

class StoryIntroductionCommentListDialogCell
{
    public StoryIntroductionCommentListDialogCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 2, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UI.Dialog.CommentListDialogCellBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void ContentResize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x20 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s1, s2
        if (ArmCondition.LE) goto B10;
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B10:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        if (w8 != 0) goto B6;
        goto B5;

    B14:
        UnresolvedCall();
    }

    public void SetActiveCautionExistsSpoilerText(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetActiveCommunityReportButton(bool active)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    protected override void SetCommentToggle(bool isOpen)
    {
        if (w1 != 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B17:

    B18:
        return;

    B19:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;

    B21:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        return;
    }

    public void SetCommunityReportButtonText(string text)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingKey);

    B5:
        UnresolvedCall();
    }

    public void SetEnableCommunityReportButton(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickCommunityReportButton(Action action)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetupFavoriteCommentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    public void SetupOutlineView(string outline)
    {
        UI.Dialog.CommentListDialogCellBase.SetBodyText(/* … */);
        TailCall(Sekai.UI.Dialog.StoryIntroductionCommentListDialogCell.ContentResize);
    }

    protected override void SetupToggle(Nullable<bool> toggleArrowStatus)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        TailCall(Sekai.UI.Dialog.CommentListDialogCellBase.SetupToggle);
    }

}
