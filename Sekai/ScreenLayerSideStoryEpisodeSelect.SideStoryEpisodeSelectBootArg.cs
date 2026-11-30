// Sekai.ScreenLayerSideStoryEpisodeSelect.SideStoryEpisodeSelectBootArg
namespace Sekai;

class ScreenLayerSideStoryEpisodeSelect.SideStoryEpisodeSelectBootArg
{
    public SideStoryEpisodeSelectBootArg(MasterGameCharacter gameCharacter)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        TailCall(Unresolved);
    }

    public MasterGameCharacter get_GameCharacter()
    {
        return Result();
    }

}
