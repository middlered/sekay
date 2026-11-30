// Sekai.ExchangeTicketTimeLimitNoticeItem
namespace Sekai;

class ExchangeTicketTimeLimitNoticeItem
{
    public ExchangeTicketTimeLimitNoticeItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(Texture iconTexture, string name, DateTime endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        CP.Extensions.StringExtensions.HasPlaceholder(/* … */);
        if (w0 == 0) goto B29;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B14:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B26:
        // cmp w8, #4
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B31;
        CallIndirect(x9);
        return;

    B29:
        if (x19 == 0) goto B31;
        TailJumpIndirect(x3);

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

}
