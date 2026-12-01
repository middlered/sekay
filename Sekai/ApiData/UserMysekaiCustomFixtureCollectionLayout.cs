// Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout
namespace Sekai.ApiData;

class UserMysekaiCustomFixtureCollectionLayout
{
    public UserMysekaiCustomFixtureCollectionLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiCustomFixtureCollectionLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B13;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B13;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B13;
        // fcmp s0, s1
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B13;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public UserMysekaiCustomFixtureCollectionLayout Clone()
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
