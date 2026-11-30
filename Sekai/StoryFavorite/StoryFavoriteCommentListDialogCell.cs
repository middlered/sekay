// Sekai.StoryFavorite.StoryFavoriteCommentListDialogCell
namespace Sekai.StoryFavorite;

class StoryFavoriteCommentListDialogCell
{
    public StoryFavoriteCommentListDialogCell()
    {
        TailCall(Sekai.UI.Dialog.CommentListDialogCellBase..ctor);
    }

    public void SetActiveCautionExistsSpoilerText(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetActiveCommunityReportButton(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetCommunityReportButtonText(string text)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B2:
        UnresolvedCall();
    }

    public void SetEnableCommunityReportButton(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickCommunityReportButton(Action action)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void Setup(StoryFavoriteCommentListDialogCellViewModel viewModel)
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

}
