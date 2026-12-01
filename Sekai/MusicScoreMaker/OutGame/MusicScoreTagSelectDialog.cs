// Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectDialog
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreTagSelectDialog
{
    public MusicScoreTagSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScoreTagSelectList.Dispose(/* … */);

    B2:
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScoreTagSelectList.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        CallIndirect(x8);

    B6:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B7:
        UnresolvedCall();
    }

    private void RefreshDecideButton()
    {
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B6;
        if (x19 == 0) goto B6;
        // cmp w8, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    private void Setup(Action<int[]> onDecide, int[] alreadySelectedTagIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreTagSelectList.Setup(/* … */);
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        // cmp w8, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        UnresolvedCall();
    }

    public static void Show(Action<int[]> onDecide, Action onCancel, int[] alreadySelectedTagIds)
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
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
