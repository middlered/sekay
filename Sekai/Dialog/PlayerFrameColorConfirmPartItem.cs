// Sekai.Dialog.PlayerFrameColorConfirmPartItem
namespace Sekai.Dialog;

class PlayerFrameColorConfirmPartItem
{
    public PlayerFrameColorConfirmPartItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int partIndex, int gameCharacterId, bool isLast)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B10;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B5:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (x22 == 0) goto B10;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B10;
        PlayerFrameColorPaletteCell.Setup(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

}
