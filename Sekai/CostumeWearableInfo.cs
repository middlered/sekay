// Sekai.CostumeWearableInfo
namespace Sekai;

class CostumeWearableInfo
{
    public CostumeWearableInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CostumeType costumeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w20, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        if (x0 != 0) goto B13;
        goto B17;

    B12:
        if (x0 == 0) goto B17;

    B13:
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;
        TMPro.TMP_Text.set_outlineColor(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
    }

}
