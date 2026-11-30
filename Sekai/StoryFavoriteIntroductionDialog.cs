// Sekai.StoryFavoriteIntroductionDialog
namespace Sekai;

class StoryFavoriteIntroductionDialog
{
    public StoryFavoriteIntroductionDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public static StoryFavoriteIntroductionDialog Create(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private StoryFavoriteIntroductionDialog.ViewType GetViewType(StoryFavoriteIntroductionDialog.ViewData viewData)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    private void OnCommunityReportButton(Action onReported)
    {
        // Generated implementations: 2, 476 bytes total.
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
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.ShowCommunityReportDialog(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.DialogBase.add_OnClose);

    B8:
        UnresolvedCall();
    }

    private void SetActiveFavoriteCommentView(bool flag)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(StoryFavoriteIntroductionDialog.ViewData viewData)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B40;
        if (x8 == 0) goto B40;
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B40;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if (x0 == 0) goto B40;
        StoryFavorite.StoryFavoriteListCell.HideOptions(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B40;
        UI.UIPartsTabGroup.Setup(/* … */);
        goto B20;

    B13:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        StoryFavoriteIntroductionDialog.SetupFavoriteCommentCellView(/* … */);

    B24:
        if (x0 == 0) goto B40;
        UI.Dialog.StoryIntroductionCommentListDialogCell.SetupOutlineView(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.GetLayerComponent<object>(/* … */);
        // cmp w20, #7
        if (x0 == 0) goto B33;
        if (ArmCondition.EQ) goto B34;
        if (x8 == 0) goto B35;
        goto B36;

    B33:
        if (ArmCondition.NE) goto B35;

    B34:
        goto B37;

    B35:

    B36:
        System.String.op_Equality(/* … */);

    B37:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        TailCall(UnityEngine.GameObject.SetActive);

    B40:
        UnresolvedCall();
    }

    private void SetupFavoriteCommentCellView(StoryFavoriteIntroductionDialog.ViewData viewData)
    {
        // Generated implementations: 3, 836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StoryFavorite.StoryFavoriteCommentListDialogCellViewModel>(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UI.Dialog.StoryIntroductionCommentListDialogCell.SetupFavoriteCommentView(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.Dialog.CommentListDialogCellBase.Show);

    B14:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
