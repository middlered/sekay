// Sekai.MusicScoreMaker.OutGame.Create.DifficultySelectButton
namespace Sekai.MusicScoreMaker.OutGame.Create;

class DifficultySelectButton
{
    public DifficultySelectButton()
    {
        TailCall(Sekai.UIPartsMusicDifficulty..ctor);
    }

    public void Setup(MasterMusicDifficultyModel musicDifficultyModel, Action onClick)
    {
        if (x1 == 0) goto B2;
        _ = MasterMusicDifficultyModel.PlayLevel;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.DifficultySelectButton.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicDifficulty musicDifficulty, int playLevel, Action onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsMusicDifficulty.Setup(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (x22 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B8;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 != 0) goto B11;
        goto B14;

    B8:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B14;

    B11:
        UI.CustomTextMesh.SetActive(/* … */);
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B14;
        System.String.ToUpper(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

}
