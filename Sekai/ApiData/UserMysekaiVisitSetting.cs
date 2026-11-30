// Sekai.ApiData.UserMysekaiVisitSetting
namespace Sekai.ApiData;

class UserMysekaiVisitSetting
{
    public UserMysekaiVisitSetting()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiRoomAcceptUserType get_MysekaiRoomAcceptType()
    {
        return Result();
    }

    private void set_MysekaiRoomAcceptType(MysekaiRoomAcceptUserType value)
    {
        return;
    }

}
