// Sekai.ApiData.UserMysekaiGrowingPlantLayout
namespace Sekai.ApiData;

class UserMysekaiGrowingPlantLayout
{
    public UserMysekaiGrowingPlantLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiGrowingPlantLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        return Result();

    B5:
        UnresolvedCall();
    }

    public UserMysekaiGrowingPlantLayout Clone()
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
