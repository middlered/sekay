// Sekai.MusicScoreMaker.OutGame.SaveDraft.MusicScoreSaveDraftConfirmDialog
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class MusicScoreSaveDraftConfirmDialog
{
    public MusicScoreSaveDraftConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        MusicScoreMaker.OutGame.SaveDraft.MusicScoreSaveDraftConfirmDialog.Dispose(/* … */);
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B15;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();

    B15:
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        NGWordChecker.CheckNGWords(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B7;

    B6:
        TailCall(Sekai.NGWordChecker.ShowNGWordSubWindow);

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B10:
        UnresolvedCall();
    }

    private void Setup(string title, string memo, Action<SaveDraftRequestData> onRequestSaveDraftCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x22 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B10;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B10:
        UnresolvedCall();
    }

    public static UniTask<SaveDraftRequestData> ShowAsync(string messageBodyKey, string okButtonLabelKey, string title, string memo, CancellationToken ct)
    {
        // Async MoveNext: 1724 bytes, 75 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MusicScoreMaker.OutGame.SaveDraft.MusicScoreSaveDraftConfirmDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 1856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
