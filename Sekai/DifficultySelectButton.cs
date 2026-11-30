// Sekai.DifficultySelectButton
namespace Sekai;

class DifficultySelectButton
{
    public DifficultySelectButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Disable()
    {
        DifficultySelectButtonBase.Disable(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B4;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnSetupView(bool isEnabledSelectedDisplay)
    {
        TailCall(Sekai.DifficultySelectButton.SetupDifficultyImage);
    }

    private void SetupDifficultyImage(bool isSelected)
    {
        if ((w1 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        System.Enum.ToString(/* … */);
        goto B7;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        System.Enum.ToString(/* … */);

    B7:
        System.String.Concat(/* … */);
        if (x20 == 0) goto B10;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

    public override void SetupEmpty(bool isSelected, Action<MusicDifficulty, bool> onClickMethod, bool isSelectable = true)
    {
        DifficultySelectButtonBase.SetupEmpty(/* … */);
        TailCall(Sekai.DifficultySelectButton.SetupDifficultyImage);
    }

    private string get_DifficultyImageOffSpriteName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

    private string get_DifficultyImageOnSpriteName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

}
