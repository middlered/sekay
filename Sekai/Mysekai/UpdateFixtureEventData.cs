// Sekai.Mysekai.UpdateFixtureEventData
namespace Sekai.Mysekai;

class UpdateFixtureEventData
{
    public UpdateFixtureEventData(int fixtureId, int textureId)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public UpdateFixtureEventData(int fixtureId, int textureId, int cardId, bool isSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    public Nullable<int> get_CardId()
    {
        return Result();
    }

    public int get_FixtureId()
    {
        return Result();
    }

    public Nullable<bool> get_IsSpecialTraining()
    {
        return Result();
    }

    public int get_TextureId()
    {
        return Result();
    }

    private void set_FixtureId(int value)
    {
        return;
    }

    private void set_TextureId(int value)
    {
        return;
    }

}
