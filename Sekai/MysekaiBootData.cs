// Sekai.MysekaiBootData
namespace Sekai;

class MysekaiBootData
{
    public MysekaiBootData(SubmitEntryData submitEntryData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MysekaiBootData(UserMysekaiGate userMysekaiGate, List<UserMysekaiGateCharacter> userMysekaiGateCharacters, List<UserMysekaiCharacterTalkWithReadHistory> talkIds, MenuScreenType screenType = (MenuScreenType)602, MysekaiSiteType siteType = (MysekaiSiteType)0, GameStateType gameStateType = (GameStateType)1, bool isOfflineMode = false, MysekaiVisitType visitType = (MysekaiVisitType)2, bool isRefreshed = false, bool hasReturnedFromOtherRoom = false, int housingExhibitionId = 0)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void AddGateCharacters(IEnumerable<UserMysekaiGateCharacter> charactersToAdd)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B67;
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
        UnresolvedCall();
        UnresolvedCall();

    B67:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B53;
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
        if (x0 == 0) goto B47;
        goto B18;

    B17:
        if (x21 == 0) goto B47;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        if (x20 == 0) goto B50;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x0 == 0) goto B51;
        UnresolvedCall();
        goto B17;

    B37:
        if (x20 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x19 != 0) goto B54;
        return;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B38;
        goto B45;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public long get_EnabledMysekaiOwnerId()
    {
        return Result();
    }

    public GameStateType get_GameStateType()
    {
        return Result();
    }

    public bool get_HasReturnedFromOtherRoom()
    {
        return Result();
    }

    public int get_HousingExhibitionId()
    {
        return Result();
    }

    public bool get_IsExhibitionMode()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsMysekaiHousingCompetitionSubmit()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsOfflineMode()
    {
        return Result();
    }

    public bool get_IsRefreshed()
    {
        return Result();
    }

    public MenuScreenType get_ScreenType()
    {
        return Result();
    }

    public MysekaiSiteType get_SiteType()
    {
        return Result();
    }

    public List<UserMysekaiCharacterTalkWithReadHistory> get_TalkIds()
    {
        return Result();
    }

    public UserMysekaiGate get_UserMysekaiGate()
    {
        return Result();
    }

    public List<UserMysekaiGateCharacter> get_UserMysekaiGateCharacters()
    {
        return Result();
    }

    public MysekaiVisitType get_VisitType()
    {
        return Result();
    }

    public void set_EnabledMysekaiOwnerId(long value)
    {
        return;
    }

    public void set_GameStateType(GameStateType value)
    {
        return;
    }

    public void set_HasReturnedFromOtherRoom(bool value)
    {
        return;
    }

    public void set_IsOfflineMode(bool value)
    {
        return;
    }

    public void set_IsRefreshed(bool value)
    {
        return;
    }

    public void set_ScreenType(MenuScreenType value)
    {
        return;
    }

    public void set_SiteType(MysekaiSiteType value)
    {
        return;
    }

    public void set_TalkIds(List<UserMysekaiCharacterTalkWithReadHistory> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMysekaiGate(UserMysekaiGate value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMysekaiGateCharacters(List<UserMysekaiGateCharacter> value)
    {
        TailCall(Unresolved);
    }

    public void set_VisitType(MysekaiVisitType value)
    {
        return;
    }

}
