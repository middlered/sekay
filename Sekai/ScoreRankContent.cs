// Sekai.ScoreRankContent
namespace Sekai;

class ScoreRankContent
{
    public ScoreRankContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(LiveType liveType)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetMusicData(MasterMusicAll all, MusicDifficulty difficulty, bool shouldShowHighScoreBadge)
    {
        TailCall(Sekai.ScoreRankContent.SetScoreRank);
    }

    private void SetScoreRank(MasterMusicAll all, MusicDifficulty difficulty, bool shouldShowHighScoreBadge)
    {
        // Generated implementations: 2, 188 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B15;
        ScoreRankContent.SetupRank(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B23;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B23;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        MusicUtility.GetScoreRankStr(/* … */);
        MusicUtility.ScoreRankStrToEnum(/* … */);
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B23;
        System.String.ToLower(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B23;
        AtlasImage.set_SpriteName(/* … */);
        if (x8 != 0) goto B16;
        goto B23;

    B15:
        ScoreRankContent.SetupRank(/* … */);
        if (x8 == 0) goto B23;

    B16:
        if (x0 == 0) goto B23;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B19;
        ScoreRankContent.SetupHighScoreBadge(/* … */);
        goto B22;

    B19:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScoreRankContent.SetupRank(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private void SetupHighScoreBadge(UserMusicResult musicResult)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        if (x0 == 0) goto B11;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void SetupRank(bool showsRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
