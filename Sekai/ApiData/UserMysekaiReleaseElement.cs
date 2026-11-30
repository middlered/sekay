// Sekai.ApiData.UserMysekaiReleaseElement
namespace Sekai.ApiData;

class UserMysekaiReleaseElement
{
    public UserMysekaiReleaseElement()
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

    public MysekaiReleaseElementType get_MysekaiReleaseElementType()
    {
        return Result();
    }

    private void set_MysekaiReleaseElementType(MysekaiReleaseElementType value)
    {
        return;
    }

}
