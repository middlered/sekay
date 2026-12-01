// Sekai.CharacterArchive.CharacterArchiveTab
namespace Sekai.CharacterArchive;

class CharacterArchiveTab
{
    public CharacterArchiveTab()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DisableClick()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void EnableClick()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void SetActiveIndexImage(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B9:
        if (x19 == 0) goto B11;

    B14:
        // cmp w20, #0
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B14;

    B11:
        UnresolvedCall();
    }

    public void Setup(string text, int index, Action<int> onClick)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        if (x19 == 0) goto B10;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B10:
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

}
