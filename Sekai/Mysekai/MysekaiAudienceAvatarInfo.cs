// Sekai.Mysekai.MysekaiAudienceAvatarInfo
namespace Sekai.Mysekai;

class MysekaiAudienceAvatarInfo
{
    public MysekaiAudienceAvatarInfo()
    {
        TailCall(Sekai.Avatar.AvatarInfoBase..ctor);
    }

    public PlayerNotifyProperty<MysekaiSiteType> get_Place()
    {
        return Result();
    }

    public PlayerNotifyProperty<PlayerPropertyConst.PlayerStatusIconType> get_PlayerStatusIconType()
    {
        return Result();
    }

    public void set_Place(PlayerNotifyProperty<MysekaiSiteType> value)
    {
        TailCall(Unresolved);
    }

    public void set_PlayerStatusIconType(PlayerNotifyProperty<PlayerPropertyConst.PlayerStatusIconType> value)
    {
        TailCall(Unresolved);
    }

}
