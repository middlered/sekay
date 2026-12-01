// Sekai.Mysekai.MysekaiBirthdayPartyUtility
namespace Sekai.Mysekai;

class MysekaiBirthdayPartyUtility
{
    public static bool IsFixtureBirthdayCutSceneActive(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B12;

    B11:
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B12:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 == 0) goto B9;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayStartTime);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool IsVirtualSingerAnniversary(MasterBirthdayParty birthdayParty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsWithinBirthdayStartTime(MasterBirthdayParty master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B5:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B6:
        UnresolvedCall();
    }

    public static bool IsWithinBirthdayStartTime(int birthdayPartyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterBirthdayParty(/* … */);
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool IsWithinBirthdayTime(MasterBirthdayParty master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B7;
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B11:
        UnresolvedCall();
    }

    public static bool IsWithinBirthdayTimeByFixtureId(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B16;

    B15:
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 == 0) goto B13;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterBirthdayParty(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

}
