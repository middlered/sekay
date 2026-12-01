// Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScorePublishConfirmView
{
    public MusicScorePublishConfirmView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B10;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.Dispose);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void RefreshDerivativeAllowed(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify);

    B2:
        UnresolvedCall();
    }

    public void RefreshDescription(string description)
    {
        if (x0 == 0) goto B2;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B2:
        UnresolvedCall();
    }

    public void RefreshDifficulty(MusicDifficulty selectedDifficulty, MusicDifficulty recommendedDifficulty, MusicDifficulty[] validDifficulties)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B26;
        if (x24 == 0) goto B16;
        // cmp w11, w9
        if (ArmCondition.HS) goto B17;
        // cmp w11, w9
        if (ArmCondition.LO) goto B18;

    B15:
        // cmp x9, x8
        goto B19;

    B16:
        goto B19;

    B17:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B15;

    B18:

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        // cmp w8, w21
        UnityEngine.UI.Toggle.SetIsOnWithoutNotify(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B27;
        // cmp w8, w20
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B29;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B5;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B30;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshMusicScoreInfo(int musicId, bool hasBaseMusicScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x0 == 0) goto B13;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        _ = MasterMusicAll.ArtistName;
        if (x22 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void RefreshPlayLevel(List<string> keys)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomDropdown.Refresh);

    B2:
        UnresolvedCall();
    }

    public void RefreshTags(List<int> selectedTagIds)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTags);

    B2:
        UnresolvedCall();
    }

    public void RefreshTitle(string title)
    {
        if (x0 == 0) goto B2;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B2:
        UnresolvedCall();
    }

    public void Setup(Action<string> onEndEditTitleSuccess, Action onEndEditTitleError, Action<string> onEndEditDescriptionSuccess, Action onEndEditDescriptionError, Action<MusicDifficulty> onDifficultySelected, Action<int> onPlayLevelSelected, Action onTagSelectStartButtonClicked, Action<int> onTagRemoved, Action<int> onDerivativeAllowedChanged)
    {
        // Generated implementations: 4, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B14;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x0 == 0) goto B14;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.SetupDifficultyToggle(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomDropdown.RegisterOnValueChanged(/* … */);
        if (x0 == 0) goto B14;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.Setup(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmView.SetupDerivativeAllowedToggle);

    B14:
        UnresolvedCall();
    }

    private void SetupDerivativeAllowedToggle(Action<int> onDerivativeAllowedChanged)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetupDifficultyToggle(Action<MusicDifficulty> onDifficultySelected)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B21;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        goto B7;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
