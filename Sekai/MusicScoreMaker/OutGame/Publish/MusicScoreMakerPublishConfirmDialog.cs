// Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScoreMakerPublishConfirmDialog
{
    public MusicScoreMakerPublishConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.Dispose(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.Dispose(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B4;
        CallIndirect(x9);

    B3:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B4:
        UnresolvedCall();
    }

    private void OnDerivativeAllowedChanged(int index)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        // cmp w1, #1
        MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyIsDerivativeAllowed(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B6:
        UnresolvedCall();
    }

    private void OnDifficultySelected(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.ApplySelectedDifficulty(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog.RefreshPlayLevel);

    B2:
        UnresolvedCall();
    }

    private void OnEndEditDescriptionError()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B5:
        UnresolvedCall();
    }

    private void OnEndEditDescriptionSuccess(string description)
    {
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B17;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        goto B4;

    B17:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyDescription(/* … */);

    B4:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.IsAllowedToPublish(/* … */);
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    private void OnEndEditTitleError()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B5:
        UnresolvedCall();
    }

    private void OnEndEditTitleSuccess(string title)
    {
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B17;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        goto B4;

    B17:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyTitle(/* … */);

    B4:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.IsAllowedToPublish(/* … */);
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    private void OnPlayLevelSelected(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.ApplyPlayLevelByIndex);

    B2:
        UnresolvedCall();
    }

    private void OnTagRemoved(int tagId)
    {
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.RemoveTag(/* … */);
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTags(/* … */);
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.IsAllowedToPublish(/* … */);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void OnTagSelectStartButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectDialog.Show);

    B5:
        UnresolvedCall();
    }

    private void OnTagsSelected(int[] selectedTagIds)
    {
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.ApplySelectedTags(/* … */);
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTags(/* … */);
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.IsAllowedToPublish(/* … */);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void RefreshDerivativeAllowed()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B5:
        UnresolvedCall();
    }

    private void RefreshDescription()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B5:
        UnresolvedCall();
    }

    private void RefreshDifficulty()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.RefreshDifficulty);

    B4:
        UnresolvedCall();
    }

    private void RefreshMusicScore()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.RefreshMusicScoreInfo);

    B4:
        UnresolvedCall();
    }

    private void RefreshPlayLevel()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomDropdown.Refresh);

    B12:
        UnresolvedCall();
    }

    private void RefreshSubmitButton()
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.IsAllowedToPublish(/* … */);
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void RefreshTags()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTags);

    B4:
        UnresolvedCall();
    }

    private void RefreshTitle()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B5:
        UnresolvedCall();
    }

    private void Setup(MusicScoreMakerData musicScoreData, bool hasBaseMusicScore, MusicDifficulty recommendedDifficulty, Action<MusicScorePublishRequestData> onRequestSubmitCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.Setup(/* … */);
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.RefreshMusicScoreInfo(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x0 == 0) goto B27;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.IsAllowedToPublish(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.RefreshDifficulty(/* … */);
        MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog.RefreshPlayLevel(/* … */);
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTags(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B27:
        UnresolvedCall();
    }

    public static UniTask<MusicScorePublishRequestData> ShowAsync(MusicScoreMakerData musicScoreData, bool hasBaseMusicScore, MusicDifficulty recommendedDifficulty, CancellationToken ct)
    {
        // Async MoveNext: 1748 bytes, 75 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 1880 bytes total.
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
        return Result();
    }

}
