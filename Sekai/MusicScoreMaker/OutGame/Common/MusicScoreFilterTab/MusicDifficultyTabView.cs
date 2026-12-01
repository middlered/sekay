// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.MusicDifficultyTabView
namespace Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab;

class MusicDifficultyTabView
{
    public MusicDifficultyTabView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(MusicDifficulty difficulty, bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.MusicDifficultyExtensions.ToDifficultyString(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.Show(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x22 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.LT) goto B9;

    B11:
        if (x0 == 0) goto B15;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (x0 == 0) goto B15;
        UI.GraphicButtonTapEffect.SetEffectColor(/* … */);
        if (x0 == 0) goto B15;
        UIPartsMusicDifficulty.Setup(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.TabViewBase.ApplySelected);

    B15:
        UnresolvedCall();
    }

}
