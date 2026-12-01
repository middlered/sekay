// Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout
namespace Sekai.ApiData;

class UserMysekaiCustomFixtureHonorLayout
{
    public UserMysekaiCustomFixtureHonorLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiCustomFixtureHonorLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B14;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        // fcmp s0, s1
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 != 0) goto B26;
        goto B14;

    B25:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;

    B26:
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B14;

    B29:
        CallIndirect(x9);
        UnresolvedCall();
        return Result();

    B30:
        _ = Mysekai.FixtureController.UId;
        if (x0 != 0) goto B29;

    B14:
        UnresolvedCall();
    }

    public UserMysekaiCustomFixtureHonorLayout Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

}
