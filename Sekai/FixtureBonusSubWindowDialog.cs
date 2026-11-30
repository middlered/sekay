// Sekai.FixtureBonusSubWindowDialog
namespace Sekai;

class FixtureBonusSubWindowDialog
{
    public FixtureBonusSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(GameCharacterIconConfiguration iconConfiguration, string beforeBonus, string afterBonus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UIPartsCharacterIcon.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B8:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        if (x22 == 0) goto B16;
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B13:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        if (x20 == 0) goto B16;
        TailJumpIndirect(x3);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

}
