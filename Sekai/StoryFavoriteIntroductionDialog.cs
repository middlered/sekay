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

    private bool IsShowPositiveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        // cmp w8, #7
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        // cmp w8, #8
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B14:

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B21:
        return Result();

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        // ccmp w8, #9, #4, ne
        return Result();

    B25:
        UnresolvedCall();
    }

    private void OnCommunityReportButton(Action onReported)
    {
        // Generated implementations: 2, 460 bytes total.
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

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B27;
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B27;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if (x0 == 0) goto B27;
        StoryFavorite.StoryFavoriteListCell.HideOptions(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B27;
        UI.UIPartsTabGroup.Setup(/* … */);
        goto B20;

    B13:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        StoryFavoriteIntroductionDialog.SetupFavoriteCommentCellView(/* … */);

    B24:
        if (x0 == 0) goto B27;
        UI.Dialog.StoryIntroductionCommentListDialogCell.SetupOutlineView(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        StoryFavoriteIntroductionDialog.IsShowPositiveButton(/* … */);
        if (x19 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();
    }

    private void SetupFavoriteCommentCellView(StoryFavoriteIntroductionDialog.ViewData viewData)
    {
        // Generated implementations: 3, 828 bytes total.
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
