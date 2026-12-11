// Sekai.CardMemorialUnpublishedLayout.TweenPositionLayout
namespace Sekai;

class CardMemorialUnpublishedLayout.TweenPositionLayout
{
    public TweenPositionLayout()
    {
        TailCall(System.Object..ctor);
    }

    public void Apply(bool isPublished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B9;
        if (x8 != 0) goto B11;
        goto B12;

    B9:
        if (x8 == 0) goto B12;

    B11:
        // cmp w20, #0
        return;

    B12:
        UnresolvedCall();
    }

}
