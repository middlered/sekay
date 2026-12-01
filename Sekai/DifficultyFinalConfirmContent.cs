// Sekai.DifficultyFinalConfirmContent
namespace Sekai;

class DifficultyFinalConfirmContent
{
    public DifficultyFinalConfirmContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(MasterMusicDifficulty masterMusicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x21 == 0) goto B10;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);
        if (x0 == 0) goto B10;
        System.String.ToUpper(/* … */);
        if (x21 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x20 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

}
