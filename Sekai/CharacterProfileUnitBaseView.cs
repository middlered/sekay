// Sekai.CharacterProfileUnitBaseView
namespace Sekai;

class CharacterProfileUnitBaseView
{
    public CharacterProfileUnitBaseView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterGameCharacter gameCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnitUtility.GetUnitColor(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        UnitUtility.GetUnitNameForProfile(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        if (x19 == 0) goto B16;
        TailJumpIndirect(x2);

    B16:
        UnresolvedCall();
    }

}
