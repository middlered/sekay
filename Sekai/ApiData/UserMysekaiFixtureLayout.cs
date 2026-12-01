// Sekai.ApiData.UserMysekaiFixtureLayout
namespace Sekai.ApiData;

class UserMysekaiFixtureLayout
{
    public UserMysekaiFixtureLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiFixtureLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B10;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.ColorId;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public UserMysekaiFixtureLayout Clone()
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
