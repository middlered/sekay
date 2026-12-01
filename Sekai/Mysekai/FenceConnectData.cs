// Sekai.Mysekai.FenceConnectData
namespace Sekai.Mysekai;

class FenceConnectData
{
    public FenceConnectData(int fixtureId, FixtureLayoutData layoutData, GridData gridData, List<FixtureController> fenceList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FenceConnectData.Initialize);
    }

    public bool CanConnect(PoleType type)
    {
        // cmp w1, #3
        if (ArmCondition.LE) goto B18;
        // cmp w1, #5
        if (ArmCondition.LE) goto B25;
        // cmp w1, #6
        if (ArmCondition.EQ) goto B31;
        // cmp w1, #7
        if (ArmCondition.EQ) goto B33;
        // cmp w1, #8
        if (ArmCondition.NE) goto B29;
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectLeftDown);

    B18:
        // cmp w1, #1
        if (ArmCondition.GT) goto B22;
        if (w1 == 0) goto B28;
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectCenterUp);

    B22:
        // cmp w1, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w1, #3
        if (ArmCondition.NE) goto B29;
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectRight);

    B25:
        // cmp w1, #4
        if (ArmCondition.EQ) goto B32;
        // cmp w1, #5
        if (ArmCondition.NE) goto B29;
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectRightDown);

    B28:
        Mysekai.FenceConnectData.CanConnectRight(/* … */);
        Mysekai.FenceConnectData.CanConnectLeft(/* … */);
        Mysekai.FenceConnectData.CanConnectCenterUp(/* … */);
        Mysekai.FenceConnectData.CanConnectCenterDown(/* … */);

    B29:
        return Result();

    B30:
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectCenterDown);

    B31:
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectLeft);

    B32:
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectRightUp);

    B33:
        TailCall(Sekai.Mysekai.FenceConnectData.CanConnectLeftUp);
    }

    public bool CanConnectCenter()
    {
        Mysekai.FenceConnectData.CanConnectRight(/* … */);
        Mysekai.FenceConnectData.CanConnectLeft(/* … */);
        Mysekai.FenceConnectData.CanConnectCenterUp(/* … */);
        Mysekai.FenceConnectData.CanConnectCenterDown(/* … */);
        return Result();
    }

    private bool CanConnectCenterDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        Mysekai.FenceConnectData.IsParallel(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return Result();

    B11:
        return Result();

    B12:
        Mysekai.FenceConnectData.IsParallel(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool CanConnectCenterUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B12;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        Mysekai.FenceConnectData.IsParallel(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        Mysekai.FenceConnectData.IsParallel(/* … */);

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool CanConnectLeft()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Mysekai.FenceConnectData.IsParallel(/* … */);
        if (w0 == 0) goto B12;
        Mysekai.FenceConnectData.IsParallel(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool CanConnectLeftDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B13:
        return Result();

    B14:
        Mysekai.FenceConnectData.IsParallel(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private bool CanConnectLeftUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool CanConnectRight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Mysekai.FenceConnectData.IsParallel(/* … */);
        if (w0 == 0) goto B12;
        Mysekai.FenceConnectData.IsParallel(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool CanConnectRightDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool CanConnectRightUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B15;
        Mysekai.FenceConnectData.IsSameMysekaiUid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B15:
        return Result();

    B18:
        Mysekai.FenceConnectData.IsParallel(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private Dictionary<ConnectType, GridPosition> GetConnectTypeToPosition(Direction direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B177:
        // cmp w19, #1
        if (ArmCondition.GT) goto B222;
        if (w19 == 0) goto B4;
        // cmp w19, #1
        if (ArmCondition.NE) goto B176;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B182;
        UnresolvedCall();

    B182:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B185;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B185:
        if (x19 == 0) goto B175;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B188;
        UnresolvedCall();

    B188:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B191;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B191:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();

    B193:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B196;
        UnresolvedCall();

    B196:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B198;
        UnresolvedCall();

    B198:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B201;
        UnresolvedCall();

    B201:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B203;
        UnresolvedCall();

    B203:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B206;
        UnresolvedCall();

    B206:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B208;
        UnresolvedCall();

    B208:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B211;
        UnresolvedCall();

    B211:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B213;
        UnresolvedCall();

    B213:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B216;
        UnresolvedCall();

    B216:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B218;
        UnresolvedCall();

    B218:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B221;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B221:
        goto B173;

    B222:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B46;
        // cmp w19, #3
        if (ArmCondition.NE) goto B176;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B226;
        UnresolvedCall();

    B226:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B229;
        UnresolvedCall();

    B229:
        if (x19 == 0) goto B175;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B232;
        UnresolvedCall();

    B232:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B235;
        UnresolvedCall();

    B235:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B237;
        UnresolvedCall();

    B237:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B240;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B240:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B242;
        UnresolvedCall();

    B242:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B245;
        UnresolvedCall();

    B245:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();

    B247:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B250;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B250:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B252;
        UnresolvedCall();

    B252:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B255;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B255:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B257;
        UnresolvedCall();

    B257:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B260;
        UnresolvedCall();

    B260:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B262;
        UnresolvedCall();

    B262:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        goto B173;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B9:
        if (x19 == 0) goto B175;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B25:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        goto B174;

    B46:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x19 == 0) goto B175;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x8 == 0) goto B175;
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B77;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B77:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B82:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        if (x8 == 0) goto B175;
        if (w9 != 0) goto B265;
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B265:

    B173:

    B174:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B175:
        UnresolvedCall();

    B176:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private FixtureController GetFixture(MysekaiUniqueID uId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B16;

    B15:

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B27;
        goto B17;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B105;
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

    B105:
        if (w9 == 0) goto B109;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B110;

    B107:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;
        goto B121;

    B109:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B107;

    B110:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B121;

    B7:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B27;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x20 == 0) goto B76;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        // cmp x8, x9
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        if (x0 == 0) goto B75;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 != 0) goto B9;

    B27:
        UnresolvedCall();
        goto B82;

    B28:

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B112;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B112:
        UnresolvedCall();
        goto B113;

    B35:

    B113:
        CallIndirect(x9);

    B37:
        if (x20 != 0) goto B84;
        if (w9 == 0) goto B119;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B120;

    B116:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B121;

    B43:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B63;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x20 == 0) goto B81;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B79;
        // cmp x8, x9
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        Mysekai.FenceConnectData.GetConnectTypeToPosition(/* … */);
        if (x20 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x20 != 0) goto B45;

    B63:
        UnresolvedCall();
        goto B82;

    B64:
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B117:
        if (x9 == 0) goto B118;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B118:
        UnresolvedCall();
        goto B122;

    B119:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B116;

    B120:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B43;

    B121:
        UnresolvedCall();

    B70:

    B122:
        CallIndirect(x9);

    B72:
        if (x19 != 0) goto B85;
        return;

    B74:
        UnresolvedCall();
        goto B82;

    B75:
        UnresolvedCall();
        goto B82;

    B76:
        UnresolvedCall();
        goto B82;

    B77:
        UnresolvedCall();
        goto B82;

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B101;
        goto B101;
        goto B101;
        goto B97;
        goto B101;
        goto B97;
        goto B101;
        goto B97;
        goto B97;
        goto B101;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B117;
        goto B72;

    B100:
        UnresolvedCall();
        goto B104;

    B101:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsExists(ConnectType target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool IsParallel(ConnectType target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B8;
        // cmp w9, #2
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #2
        return Result();

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsSameMysekaiUid(ConnectType left, ConnectType right)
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

    B2:
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B62;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B9;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B17;

    B9:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B10:
        if (w8 == 0) goto B13;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 != 0) goto B14;
        goto B18;

    B13:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B18;

    B14:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B62;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B19;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B20:
        if (w8 == 0) goto B23;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 != 0) goto B24;
        goto B18;

    B23:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B18;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        goto B49;

    B48:

    B49:

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B64;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B28;
        if (w20 == 0) goto B28;
        goto B80;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w20, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        goto B50;

    B59:

    B80:
        // cmp w20, #0xa
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B76;

    B81:
        goto B18;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B74;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:

    B74:
        // cmp w20, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B81;

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Update()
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

    B2:
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B66;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B67;

    B63:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B68;

    B9:
        System.Array.GetEnumerator(/* … */);

    B10:
        if (x22 == 0) goto B40;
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
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x22 == 0) goto B42;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B44;
        // cmp x8, x9
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        if (x20 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        Mysekai.FenceConnectData.UpdateConnectData(/* … */);
        goto B10;

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B64:
        if (x9 == 0) goto B65;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B63;

    B67:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B9;

    B68:
        UnresolvedCall();

    B36:

    B69:
        CallIndirect(x9);

    B38:
        if (x19 != 0) goto B48;
        return;

    B40:
        UnresolvedCall();
        goto B46;

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B70:
        UnresolvedCall();
        goto B46;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B46:

    B48:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B64;
        goto B38;

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateConnectData(ConnectType type, GridPosition position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B7;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (w8 == 0) goto B11;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B6;
        goto B12;

    B11:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B6;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.TileData.JointFixtureUIDs;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.FenceConnectData.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x21 == 0) goto B22;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B6;
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w0 == 0) goto B19;
        _ = Mysekai.FixtureController.FixtureDirection;
        // cmp w8, #2
        goto B20;

    B19:

    B20:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public Direction get_Direction()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private GridPosition get_PositionDL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionDR()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionLD()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionLU()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionRD()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionRU()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionUL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GridPosition get_PositionUR()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private Dictionary<ConnectType, FenceConnectData.ConnectDirection> get__connectMap()
    {
        return Result();
    }

}
