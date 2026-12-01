// Sekai.UIPartsMusicDifficultyClearStatus
namespace Sekai;

class UIPartsMusicDifficultyClearStatus
{
    public UIPartsMusicDifficultyClearStatus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetClearStatusImage(MusicDifficulty musicDifficulty, bool existsDifficulty, MusicClearStatus clearStatus)
    {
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
        CallConstructor<System.Text.StringBuilder>(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B5;
        if (x20 == 0) goto B20;
        System.Text.StringBuilder.Append(/* … */);

    B5:
        if ((w22 & (1UL << 0)) == 0) goto B10;
        // cmp w21, #2
        if (ArmCondition.GT) goto B26;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B14;
        // cmp w21, #2
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B20;
        goto B12;

    B26:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w21, #4
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B20;
        goto B12;

    B10:
        if (x20 == 0) goto B20;

    B12:
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x19 == 0) goto B20;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B14:
        if (x20 == 0) goto B20;
        goto B12;

    B16:
        if (x20 == 0) goto B20;
        goto B12;

    B20:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAll musicAll, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus)
    {
        if (x1 == 0) goto B2;
        MasterMusicAll.ExistDifficulty(/* … */);
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.SetClearStatusImage);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAll musicAll, UserMusicResult musicResult)
    {
        if (x2 == 0) goto B3;
        _ = UserMusicResult.MusicDifficulty;
        _ = UserMusicResult.MusicDifficulty;
        if (x22 == 0) goto B3;
        MasterMusicAll.ExistDifficulty(/* … */);
        _ = UserMusicResult.ClearStatus;
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.SetClearStatusImage);

    B3:
        UnresolvedCall();
    }

    public void Setup(MusicDifficulty musicDifficulty, MusicClearStatus clearStatus)
    {
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.SetClearStatusImage);
    }

    public void Show()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
