// Sekai.AwardGetDialog
namespace Sekai;

class AwardGetDialog
{
    public AwardGetDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Initialize(AwardGetDialog.DummyAwardData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        System.String.Format(/* … */);
        if (x20 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}
