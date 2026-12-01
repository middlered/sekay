// Sekai.Mysekai.MysekaiConvertStartConfirmViewModel
namespace Sekai.Mysekai;

class MysekaiConvertStartConfirmViewModel
{
    public MysekaiConvertStartConfirmViewModel(IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B15;

    B8:

    B15:
        CallIndirect(x8);
        if (w8 == 0) goto B18;
        System.TimeSpan.FromMinutes(/* … */);
        if (w9 == 0) goto B19;

    B17:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
        System.TimeSpan.FromMinutes(/* … */);
        if (w9 != 0) goto B17;

    B19:
        UnresolvedCall();
        goto B17;

    B10:
        UnresolvedCall();
    }

    public string GetShortenByJoinedPassMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiConvertUtility.GetConvertTimeDecreaseRate(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Cysharp.Text.ZString.CreateUtf8StringBuilder(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Cysharp.Text.Utf8ValueStringBuilder.AppendFormat<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Text.Utf8ValueStringBuilder.ToString(/* … */);
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x19 != 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        goto B9;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsShowsPassExpirationWarning()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = ClientConfig.Mysekai.ConvertStartConfirmRemainingDaysUntilPassExpirationWarning;
        if (w8 == 0) goto B9;
        Mysekai.MysekaiUtility.GetRemainingTimeValidMysekaiColorfulPass(/* … */);
        if (w8 == 0) goto B10;

    B8:
        _ = System.TimeSpan.TotalDays;
        // fcmp d0, d1
        return Result();

    B9:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetRemainingTimeValidMysekaiColorfulPass(/* … */);
        if (w8 != 0) goto B8;

    B10:
        UnresolvedCall();
        goto B8;
    }

    public bool IsShowsShortenByJoinedPassBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass);
    }

}
