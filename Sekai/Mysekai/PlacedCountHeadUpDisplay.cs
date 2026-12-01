// Sekai.Mysekai.PlacedCountHeadUpDisplay
namespace Sekai.Mysekai;

class PlacedCountHeadUpDisplay
{
    public PlacedCountHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        TailJumpIndirect(x2);
    }

    public void UpdateView(int remain)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #0
        if (ArmCondition.LE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x19 != 0) goto B14;
        goto B15;

    B12:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B15;

    B14:
        CallIndirect(x9);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

}
