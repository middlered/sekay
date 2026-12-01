// Sekai.PlayerFrameColorPaletteCell
namespace Sekai;

class PlayerFrameColorPaletteCell
{
    public PlayerFrameColorPaletteCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private string GetCharacterIconSpriteName(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B4;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B4:
        return Result();
    }

    public void Setup(int gameCharacterId, bool isSelected, Action<int> onTap)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetCharacterColor(/* … */);
        if (x23 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w22 == 0) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 != 0) goto B13;
        goto B15;

    B12:
        if (x21 == 0) goto B15;

    B13:
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B15;
        // cmp x8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

}
