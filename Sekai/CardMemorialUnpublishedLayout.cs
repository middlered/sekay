// Sekai.CardMemorialUnpublishedLayout
namespace Sekai;

class CardMemorialUnpublishedLayout
{
    public CardMemorialUnpublishedLayout()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Apply(bool isPublished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B6;

    B5:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B8;

    B6:
        if (x0 == 0) goto B5;
        CardMemorialUnpublishedLayout.RectLayout.Apply(/* … */);
        goto B5;

    B8:
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B12;

    B11:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B14;

    B12:
        if (x0 == 0) goto B11;
        CardMemorialUnpublishedLayout.SpriteLayout.Apply(/* … */);
        goto B11;

    B14:
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B18;

    B17:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B20;

    B18:
        if (x0 == 0) goto B17;
        CardMemorialUnpublishedLayout.TweenPositionLayout.Apply(/* … */);
        goto B17;

    B20:
        if (x21 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B25;

    B23:
        UnityEngine.GameObject.SetActive(/* … */);

    B24:
        // cmp x22, x8
        if (ArmCondition.GE) goto B31;

    B25:
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        goto B29;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B29:
        if (x20 != 0) goto B23;
        UnresolvedCall();

    B31:
        return;
    }

}
