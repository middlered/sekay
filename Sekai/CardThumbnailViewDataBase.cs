// Sekai.CardThumbnailViewDataBase
namespace Sekai;

class CardThumbnailViewDataBase
{
    public CardThumbnailViewDataBase(CardViewDataBase data)
    {
        TailCall(Sekai.CardViewDataBase..ctor);
    }

    public CardThumbnailViewDataBase(MultiLivePartyMember multiLivePartyMember)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardThumbnailViewDataBase(PlayerInfo playerInfo)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardThumbnailViewDataBase(UserCard userCard)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardThumbnailViewDataBase(UserCard userCard, bool isIlustNormal)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardThumbnailViewDataBase(UserResource resource)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardThumbnailViewDataBase(UserResource resource, bool isIlustNormal)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public bool get_IsAnimatedVariant()
    {
        return Result();
    }

    public bool get_IsNotShowLeaderLabel()
    {
        return Result();
    }

    public CardThumbnailViewDataBase.DispParamType get_ParamType()
    {
        return Result();
    }

    public void set_IsAnimatedVariant(bool value)
    {
        return;
    }

    public void set_IsNotShowLeaderLabel(bool value)
    {
        return;
    }

    public void set_ParamType(CardThumbnailViewDataBase.DispParamType value)
    {
        return;
    }

}
