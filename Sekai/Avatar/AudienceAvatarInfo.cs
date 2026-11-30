// Sekai.Avatar.AudienceAvatarInfo
namespace Sekai.Avatar;

class AudienceAvatarInfo
{
    public AudienceAvatarInfo()
    {
        TailCall(System.Object..ctor);
    }

    public PlayerNotifyProperty<NavigationPropertyConst.AreaType> get_CurrentArea()
    {
        return Result();
    }

    public PlayerNotifyProperty<PlayerPropertyConst.LobbyStatus> get_LobbyStatus()
    {
        return Result();
    }

    public PlayerNotifyProperty<PlayerPropertyConst.Place> get_Place()
    {
        return Result();
    }

    public PlayerNotifyProperty<int> get_SittingBench()
    {
        return Result();
    }

    public PlayerNotifyProperty<bool> get_SittingSlide()
    {
        return Result();
    }

    public PlayerNotifyProperty<int> get_SittingSwing()
    {
        return Result();
    }

    public void set_CurrentArea(PlayerNotifyProperty<NavigationPropertyConst.AreaType> value)
    {
        TailCall(Unresolved);
    }

    public void set_LobbyStatus(PlayerNotifyProperty<PlayerPropertyConst.LobbyStatus> value)
    {
        TailCall(Unresolved);
    }

    public void set_Place(PlayerNotifyProperty<PlayerPropertyConst.Place> value)
    {
        TailCall(Unresolved);
    }

    public void set_SittingBench(PlayerNotifyProperty<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_SittingSlide(PlayerNotifyProperty<bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_SittingSwing(PlayerNotifyProperty<int> value)
    {
        TailCall(Unresolved);
    }

}
