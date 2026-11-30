// Sekai.AppendDifficultySelectButton
namespace Sekai;

class AppendDifficultySelectButton
{
    public AppendDifficultySelectButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Disable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        DifficultySelectButtonBase.Disable(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        DifficultySelectButtonBase.Disable(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    protected override void OnSetupView(bool isEnabledSelectedDisplay)
    {
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
