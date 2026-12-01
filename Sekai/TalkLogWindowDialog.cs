// Sekai.TalkLogWindowDialog
namespace Sekai;

class TalkLogWindowDialog
{
    public TalkLogWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void AddLog(int character2dId, string viewName, string textBody, string voiceId, int bookmarkSequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<TalkLogWindowCell.ViewData>(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        TalkLogWindowCell.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void CloseImmediately()
    {
        TailCall(Sekai.DialogBase.DestroyMyself);
    }

    protected override void CloseProcess()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    public void Initialize(Action onClose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        SubWindowDialog.Initialize(/* … */);
        TailCall(Sekai.TalkLogWindowDialog.ResetCells);
    }

    private void OnClickVoice(TalkLogWindowCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlayVoice(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.GetPlayback(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public override void Open()
    {
        DialogBase.OpenPreprocess(/* … */);
        SubWindowDialog.HideImmediately(/* … */);
        TailJumpIndirect(x2);
    }

    public void ResetCells()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x20 != 0) goto B7;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x20 != 0) goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B7:
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        TailCall(System.Array.Clear);

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void Show()
    {
        SubWindowDialog.Show(/* … */);
        TalkLogWindowDialog.UpdateCellView(/* … */);
        TailCall(Sekai.TalkLogWindowDialog.ShowLatestLog);
    }

    private void ShowLatestLog()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition);

    B5:
        UnresolvedCall();
    }

    private void UpdateCellView()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

}
