// Sekai.CardMemorialUnpublishedLayout.RectLayout
namespace Sekai;

class CardMemorialUnpublishedLayout.RectLayout
{
    public RectLayout()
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.sizeDelta;

    B10:
        if (w20 == 0) goto B14;
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B18;
        goto B17;

    B14:
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B18;

    B17:
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B18:
        UnresolvedCall();
    }

}
