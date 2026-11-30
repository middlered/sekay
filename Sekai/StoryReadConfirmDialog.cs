// Sekai.StoryReadConfirmDialog
namespace Sekai;

class StoryReadConfirmDialog
{
    public StoryReadConfirmDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void CloseAnimation()
    {
        DialogBase.CloseAnimation(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    private void OnClickExistVoiceRead()
    {
        TailJumpIndirect(x2);
    }

    private void OnClickNoneVoiceRead()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnClosed()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsEpisodeCharacterGroup.Dispose);

    B2:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    private void SetContentSize(bool showsCharacters)
    {
        // cmp w1, #0
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        // cmp w8, #0
        DialogSizeFitter.Setup(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        // cmp w19, #0
        UnityEngine.RectOffset.set_top(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #0
        TailCall(UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_spacing);

    B6:
        UnresolvedCall();
    }

    private void SetVoiceInfoSize(bool showsCharacters)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B3;
        // cmp w19, #0
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B3:
        UnresolvedCall();
    }

    public UniTask<StoryReadConfirmDialog.ConfirmResult> SetupAsync(StoryType storyType, int episodeId, string scenarioId, string scenarioBundleName, string voiceBundleName, bool isUseConsecutiveScenario)
    {
        // Async MoveNext: 2628 bytes, 131 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Common1ButtonDialog.Open x1
        // Async call: Sekai.DialogBase.DestroyMyself x2
        // Async call: Sekai.ScenarioUtility.GetDownloadInfo x2
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: Sekai.StoryReadConfirmDialog.SetContentSize x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupCore x1
        // Async call: Sekai.UIPartsEpisodeCharacterGroup.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.RectTransform.get_sizeDelta x1
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Generated implementations: 5, 2776 bytes total.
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
        return Result();
    }

    private void SetupCore(long noneVoiceSize, long existVoiceSize)
    {
        // Generated implementations: 2, 20 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B5;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;

    B5:
        UnresolvedCall();

    B6:

    B7:
        UnresolvedCall();
        if (x21 == 0) goto B24;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Math.Round(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B30;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B13:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (x21 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);
        // cmp x20, #0
        if (ArmCondition.LE) goto B26;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Math.Round(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B21:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (x20 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B28;

    B24:
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);
        // cmp x20, #0
        if (ArmCondition.GT) goto B16;

    B26:
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B28:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
