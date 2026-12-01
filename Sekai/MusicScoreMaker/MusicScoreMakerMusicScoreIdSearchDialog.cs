// Sekai.MusicScoreMaker.MusicScoreMakerMusicScoreIdSearchDialog
namespace Sekai.MusicScoreMaker;

class MusicScoreMakerMusicScoreIdSearchDialog
{
    public MusicScoreMakerMusicScoreIdSearchDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    private UniTask ExecuteFind()
    {
        // Async MoveNext: 1560 bytes, 91 blocks, 35 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MusicScoreMaker.MusicScoreMakerMusicScoreIdSearchDialog.ShowNotFound x2
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.ConvertToMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedIdSet x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Generated implementations: 2, 1572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool IsAsciiAlphaNumeric(char character)
    {
        // cmp w0, #0x2d
        // ccmp w0, w12, #4, ne
        // ccmp w11, #0x1a, #0, ne
        // cmp w9, #0x1a
        // cmp w8, #0xa
        return Result();
    }

    private bool IsValidMusicScoreId()
    {
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        if (x0 == 0) goto B13;
        // cmp w8, w9
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        goto B8;

    B7:
        if (x0 == 0) goto B13;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B2;
        _ = System.String.Chars;
        // cmp w8, #0xa
        // ccmp w8, #0x1a, #0, hs
        if (ArmCondition.LO) goto B7;
        // cmp w8, #0x5f
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #0x2d
        if (ArmCondition.EQ) goto B7;
        return Result();

    B13:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.LE) goto B6;

    B5:
        TailCall(Sekai.MusicScoreMaker.MusicScoreMakerMusicScoreIdSearchDialog.ShowNotFound);

    B6:
        goto B8;

    B7:
        if (x0 == 0) goto B16;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        _ = System.String.Chars;
        // cmp w8, #0xa
        // ccmp w8, #0x1a, #0, hs
        if (ArmCondition.LO) goto B7;
        // cmp w8, #0x5f
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #0x2d
        if (ArmCondition.EQ) goto B7;
        goto B5;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void OnEndEditMusicScoreIdSuccess(string musicScoreId)
    {
        TailCall(Unresolved);
    }

    private void OnValueChangedMusicScoreId(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x20 == 0) goto B35;
        // cmp w21, w22
        if (ArmCondition.LE) goto B27;
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        System.Math.Min(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        if (x21 == 0) goto B23;
        goto B14;

    B11:
        // cmp w22, w8
        if (ArmCondition.HS) goto B36;

    B13:
        // cmp w23, w8
        if (ArmCondition.GE) goto B25;

    B14:
        // cmp w22, w8
        if (ArmCondition.GE) goto B25;
        _ = System.String.Chars;
        // cmp w8, #0xa
        // ccmp w8, #0x1a, #0, hs
        if (ArmCondition.LO) goto B11;
        // cmp w8, #0x5f
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #0x2d
        if (ArmCondition.EQ) goto B11;
        goto B13;

    B19:
        _ = System.String.Chars;
        // cmp w8, #0xa
        // ccmp w8, #0x1a, #0, hs
        if (ArmCondition.LO) goto B35;
        // cmp w8, #0x2d
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #0x5f
        if (ArmCondition.EQ) goto B35;
        // cmp w22, w8
        if (ArmCondition.GE) goto B24;

    B23:
        // cmp w8, #1
        if (ArmCondition.GE) goto B19;

    B24:

    B25:
        System.String.CreateString(/* … */);
        if (x19 == 0) goto B35;
        TailCall(TMPro.TMP_InputField.SetTextWithoutNotify);

    B27:
        // cmp w21, #1
        if (ArmCondition.LT) goto B3;
        goto B30;

    B29:
        // cmp w21, w8
        if (ArmCondition.GE) goto B3;

    B30:
        _ = System.String.Chars;
        // cmp w8, #0xa
        // ccmp w8, #0x1a, #0, hs
        if (ArmCondition.LO) goto B29;
        // cmp w8, #0x5f
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0x2d
        if (ArmCondition.EQ) goto B29;
        if (w8 != 0) goto B8;
        goto B7;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    private void Setup(Action<MusicScoreData> onSearchMusicScoreDataCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = ClientConfig.MusicScoreMaker.MusicScoreIdMaxLength;
        if (x0 == 0) goto B9;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public static MusicScoreMakerMusicScoreIdSearchDialog Show(Action<MusicScoreData> onSearchMusicScoreDataCallback)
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
        MusicScoreMaker.MusicScoreMakerMusicScoreIdSearchDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private void ShowNotFound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

}
