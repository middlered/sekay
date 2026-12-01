// Sekai.UIPartsMusicDifficultyPlayLevel
namespace Sekai;

class UIPartsMusicDifficultyPlayLevel
{
    public UIPartsMusicDifficultyPlayLevel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Hide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.Hide);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UIPartsMusicDifficulty.Setup(/* … */);
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B14;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 != 0) goto B15;
        goto B9;

    B14:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B9;

    B15:
        UI.CustomTextMesh.SetActive(/* … */);
        if (w9 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B19:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B9;
        System.String.ToUpper(/* … */);
        if (x20 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.Show);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
