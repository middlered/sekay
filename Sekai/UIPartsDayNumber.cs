// Sekai.UIPartsDayNumber
namespace Sekai;

class UIPartsDayNumber
{
    public UIPartsDayNumber()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();
    }

    private ValueTuple<Color, Color> GetColor(UIPartsDayNumber.LetterColor color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (w20 == 0) goto B14;
        // cmp w20, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B14:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private ValueTuple<List<string>, List<string>> GetSpriteNames(string number)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B5:
        _ = System.String.Chars;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Char.ToString(/* … */);
        System.Int32.Parse(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x21 == 0) goto B24;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B22:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void SetDay(string day, List<CustomImage> days, List<CustomImage> outlineDays)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass45_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void SetDay(string day, List<CustomImage> days, List<CustomImage> outlineDays, UIPartsDayNumber.LetterColor color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass46_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetColor(/* … */);
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetHour(string hour, List<CustomImage> hours, List<CustomImage> outlineHours)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass47_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void SetHour(string hour, List<CustomImage> hours, List<CustomImage> outlineHours, UIPartsDayNumber.LetterColor color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass48_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetColor(/* … */);
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetMinute(string minute, List<CustomImage> minutes, List<CustomImage> outlineMinutes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass49_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void SetMinute(string minute, List<CustomImage> minutes, List<CustomImage> outlineMinutes, UIPartsDayNumber.LetterColor color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass50_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetColor(/* … */);
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetMonth(string month, List<CustomImage> months, List<CustomImage> outlineMonths)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass43_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void SetMonth(string month, List<CustomImage> months, List<CustomImage> outlineMonths, UIPartsDayNumber.LetterColor color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass44_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UIPartsDayNumber.GetColor(/* … */);
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetWeekly(DateTime startTime, CustomImage weekly, CustomImage outlineWeekly, UIPartsDayNumber.LetterColor color, string weekColorPostFix = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsDayNumber.GetColor(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.DayOfWeek;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B7;
        AtlasImage.set_SpriteName(/* … */);
        CallIndirect(x9);
        _ = System.DateTime.DayOfWeek;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B7;
        AtlasImage.set_SpriteName(/* … */);
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    private void SetWeekly(DateTime startTime, CustomImage weekly, CustomImage outlineWeekly, string weekColorPostFix = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.DayOfWeek;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B7;
        AtlasImage.set_SpriteName(/* … */);
        _ = System.DateTime.DayOfWeek;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B7;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void SetYear(string year, List<CustomImage> years, List<CustomImage> outlineYears)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass41_0>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetYear(string year, List<CustomImage> years, List<CustomImage> outlineYears, UIPartsDayNumber.LetterColor color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<UIPartsDayNumber.<>c__DisplayClass42_0>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UIPartsDayNumber.GetColor(/* … */);
        UIPartsDayNumber.GetSpriteNames(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(DateTime startTime, DateTime endTime, UIPartsDayNumber.LetterColor color, bool isUseYear = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B4;
        Extensions.DateTimeExtenstions.ToYearString(/* … */);
        UIPartsDayNumber.SetYear(/* … */);

    B4:
        Extensions.DateTimeExtenstions.ToMonthString(/* … */);
        UIPartsDayNumber.SetMonth(/* … */);
        Extensions.DateTimeExtenstions.ToDayString(/* … */);
        UIPartsDayNumber.SetDay(/* … */);
        UIPartsDayNumber.SetWeekly(/* … */);
        Extensions.DateTimeExtenstions.ToHourString(/* … */);
        UIPartsDayNumber.SetHour(/* … */);
        Extensions.DateTimeExtenstions.ToMinuteString(/* … */);
        UIPartsDayNumber.SetMinute(/* … */);
        Extensions.DateTimeExtenstions.ToMonthString(/* … */);
        UIPartsDayNumber.SetMonth(/* … */);
        Extensions.DateTimeExtenstions.ToDayString(/* … */);
        UIPartsDayNumber.SetDay(/* … */);
        UIPartsDayNumber.SetWeekly(/* … */);
        Extensions.DateTimeExtenstions.ToHourString(/* … */);
        UIPartsDayNumber.SetHour(/* … */);
        Extensions.DateTimeExtenstions.ToMinuteString(/* … */);
        UIPartsDayNumber.SetMinute(/* … */);
        UIPartsDayNumber.GetColor(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(DateTime startTime, DateTime endTime, bool isUseYear = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B4;
        Extensions.DateTimeExtenstions.ToYearString(/* … */);
        UIPartsDayNumber.SetYear(/* … */);

    B4:
        Extensions.DateTimeExtenstions.ToMonthString(/* … */);
        UIPartsDayNumber.SetMonth(/* … */);
        Extensions.DateTimeExtenstions.ToDayString(/* … */);
        UIPartsDayNumber.SetDay(/* … */);
        UIPartsDayNumber.SetWeekly(/* … */);
        Extensions.DateTimeExtenstions.ToHourString(/* … */);
        UIPartsDayNumber.SetHour(/* … */);
        Extensions.DateTimeExtenstions.ToMinuteString(/* … */);
        UIPartsDayNumber.SetMinute(/* … */);
        Extensions.DateTimeExtenstions.ToMonthString(/* … */);
        UIPartsDayNumber.SetMonth(/* … */);
        Extensions.DateTimeExtenstions.ToDayString(/* … */);
        UIPartsDayNumber.SetDay(/* … */);
        UIPartsDayNumber.SetWeekly(/* … */);
        Extensions.DateTimeExtenstions.ToHourString(/* … */);
        UIPartsDayNumber.SetHour(/* … */);
        Extensions.DateTimeExtenstions.ToMinuteString(/* … */);
        TailCall(Sekai.UIPartsDayNumber.SetMinute);
    }

    public void Setup(DateTime startTime, UIPartsDayNumber.LetterColor color, bool isUseYear = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B4;
        Extensions.DateTimeExtenstions.ToYearString(/* … */);
        UIPartsDayNumber.SetYear(/* … */);

    B4:
        Extensions.DateTimeExtenstions.ToMonthString(/* … */);
        UIPartsDayNumber.SetMonth(/* … */);
        Extensions.DateTimeExtenstions.ToDayString(/* … */);
        UIPartsDayNumber.SetDay(/* … */);
        UIPartsDayNumber.SetWeekly(/* … */);
        Extensions.DateTimeExtenstions.ToHourString(/* … */);
        UIPartsDayNumber.SetHour(/* … */);
        Extensions.DateTimeExtenstions.ToMinuteString(/* … */);
        UIPartsDayNumber.SetMinute(/* … */);
        UIPartsDayNumber.GetColor(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(DateTime startTime, bool isUseYear = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B4;
        Extensions.DateTimeExtenstions.ToYearString(/* … */);
        UIPartsDayNumber.SetYear(/* … */);

    B4:
        Extensions.DateTimeExtenstions.ToMonthString(/* … */);
        UIPartsDayNumber.SetMonth(/* … */);
        Extensions.DateTimeExtenstions.ToDayString(/* … */);
        UIPartsDayNumber.SetDay(/* … */);
        UIPartsDayNumber.SetWeekly(/* … */);
        Extensions.DateTimeExtenstions.ToHourString(/* … */);
        UIPartsDayNumber.SetHour(/* … */);
        Extensions.DateTimeExtenstions.ToMinuteString(/* … */);
        TailCall(Sekai.UIPartsDayNumber.SetMinute);
    }

    public void Setup(long startTime, long endTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TailCall(Sekai.UIPartsDayNumber.Setup);
    }

    public void Setup(ulong startTime, ulong endTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TailCall(Sekai.UIPartsDayNumber.Setup);
    }

    // Generated implementations without a unique parent method: 10.
}
