// Sekai.CardMemorialPeriodNoticeListCell
namespace Sekai;

class CardMemorialPeriodNoticeListCell
{
    public CardMemorialPeriodNoticeListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B57;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x21 == 0) goto B54;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        // cmp w10, w9
        if (ArmCondition.LO) goto B52;
        // cmp x8, x1
        if (ArmCondition.NE) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x9);

    B34:
        if (x21 != 0) goto B58;
        if (x19 == 0) goto B57;
        _ = UserResource.ResourceType;
        // cmp w0, #8
        if (ArmCondition.NE) goto B39;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B57;
        UIPartsThumbnail.Stretch(/* … */);
        goto B47;

    B39:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B41:
        if (w8 == 0) goto B50;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B27;
        goto B34;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
