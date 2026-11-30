// Sekai.ApiData.MasterMysekaiPhotoEffect
namespace Sekai.ApiData;

class MasterMysekaiPhotoEffect
{
    public MasterMysekaiPhotoEffect()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiPhotoEffectType get_PhotoEffectType()
    {
        return Result();
    }

    private void set_PhotoEffectType(MysekaiPhotoEffectType value)
    {
        return;
    }

}
