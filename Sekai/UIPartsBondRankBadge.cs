// Sekai.UIPartsBondRankBadge
namespace Sekai;

class UIPartsBondRankBadge
{
    public UIPartsBondRankBadge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Play()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void Setup(int rank)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

}
