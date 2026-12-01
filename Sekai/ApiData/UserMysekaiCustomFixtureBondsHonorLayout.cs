// Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout
namespace Sekai.ApiData;

class UserMysekaiCustomFixtureBondsHonorLayout
{
    public UserMysekaiCustomFixtureBondsHonorLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiCustomFixtureBondsHonorLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B16;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B15;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B15;
        // fcmp s0, s1
        if (x8 == 0) goto B15;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserMysekaiCustomFixtureBondsHonorLayout Clone()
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
