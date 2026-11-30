// Sekai.UIPartsMusicDifficultyPlayLevel
namespace Sekai;

class UIPartsMusicDifficultyPlayLevel
{
    public UIPartsMusicDifficultyPlayLevel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterMusicDifficultyModel musicDifficultyModel)
    {
        if (x1 == 0) goto B2;
        _ = MasterMusicDifficultyModel.PlayLevel;
        TailCall(Sekai.UIPartsMusicDifficultyPlayLevel.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicDifficulty musicDifficulty, int playLevel)
    {
        UIPartsMusicDifficulty.Setup(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B5;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 != 0) goto B8;
        goto B9;

    B5:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B9;

    B8:
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
