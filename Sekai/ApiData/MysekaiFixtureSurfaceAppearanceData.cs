// Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData
namespace Sekai.ApiData;

class MysekaiFixtureSurfaceAppearanceData
{
    public MysekaiFixtureSurfaceAppearanceData()
    {
        TailCall(System.Object..ctor);
    }

    public void CalculatePutCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public MysekaiFixtureSurfaceAppearanceData Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        MessagePack.MessagePackSerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        MessagePack.MessagePackSerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void ConvertToEnum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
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

    public int get_PutCost()
    {
        return Result();
    }

    public MysekaiFixtureSurfaceAppearanceType get_SurfaceAppearanceType()
    {
        return Result();
    }

    private void set_PutCost(int value)
    {
        return;
    }

    private void set_SurfaceAppearanceType(MysekaiFixtureSurfaceAppearanceType value)
    {
        return;
    }

}
