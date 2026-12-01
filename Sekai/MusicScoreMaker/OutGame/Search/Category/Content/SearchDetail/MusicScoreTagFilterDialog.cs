// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterDialog
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicScoreTagFilterDialog
{
    public MusicScoreTagFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B4;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B4;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B4;
        CallIndirect(x9);

    B3:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void Setup(Action<int> onDecide, int initialSelectedTagId)
    {
        UnresolvedCall();
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterList.Setup(/* … */);
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    public static void Show(Action<int> onDecide, Action onCancel, int initialSelectedTagId = -1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
