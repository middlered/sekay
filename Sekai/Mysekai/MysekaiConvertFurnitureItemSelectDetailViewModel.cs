// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectDetailViewModel
{
    public MysekaiConvertFurnitureItemSelectDetailViewModel(int convertSlotId, IMysekaiConvertItemModel convertItemModel, Action onConvertStart)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public string GetEndAtMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.DateTime.ToString(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetOnceConvertibleCount()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertUtility.GetOnceConvertibleCount);
    }

    public string GetResetAtMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.DateTime.ToString(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetShortenByJoinedPassMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiConvertUtility.GetConvertTimeDecreaseRate(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public void InvokeConvertStart()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Setup(int convertCount = 1)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B11;
        goto B36;

    B9:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.SetupEmpty);

    B10:
        CallIndirect(x8);
        if (x20 == 0) goto B36;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x21 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B36;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B43;

    B35:
        CallIndirect(x8);
        if (x20 != 0) goto B30;

    B36:
        UnresolvedCall();

    B37:

    B43:
        CallIndirect(x8);
        if (w8 == 0) goto B46;
        System.TimeSpan.FromMinutes(/* … */);
        if (w9 == 0) goto B47;

    B45:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        TailCall(Unresolved);

    B46:
        UnresolvedCall();
        System.TimeSpan.FromMinutes(/* … */);
        if (w9 != 0) goto B45;

    B47:
        UnresolvedCall();
        goto B45;
    }

    private void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        goto B4;
    }

    public bool ShowsNotEnoughResourceBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B10;
        goto B24;

    B9:
        CallIndirect(x8);
        if (w0 == 0) goto B24;

    B10:
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B24;

    B16:
        if (x19 == 0) goto B22;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B26;

    B22:
        return Result();

    B23:
        CallIndirect(x8);
        if (w0 != 0) goto B16;

    B24:
        return Result();

    B25:

    B26:
        CallIndirect(x8);
        return Result();

    B27:
        UnresolvedCall();
    }

    public bool ShowsShortenByJoinedPassBalloon()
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

    public MysekaiConvertFurnitureConsumedResourceCell.ViewData[] get_ConsumedResourceCellDataList()
    {
        return Result();
    }

    public int get_ConvertCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public IMysekaiConvertItemModel get_ConvertItemModel()
    {
        return Result();
    }

    public string get_ConvertTimeString()
    {
        return Result();
    }

    public int get_ConvertibleCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_EnoughConsumedResources()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_HasConvertLimit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_HasConvertibleCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_IsAllowedToConvertStart()
    {
        return Result();
    }

    public bool get_IsEmpty()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsLimited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return Result();

    B9:
        TailJumpIndirect(x2);
    }

    public bool get_IsReleased()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_IsResetItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public int get_OnceConvertMinCount()
    {
        return Result();
    }

    private void set_ConsumedResourceCellDataList(MysekaiConvertFurnitureConsumedResourceCell.ViewData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ConvertTimeString(string value)
    {
        TailCall(Unresolved);
    }

    private void set_IsAllowedToConvertStart(bool value)
    {
        return;
    }

}
