// Sekai.UserStoryLogSettingExtensions
namespace Sekai;

class UserStoryLogSettingExtensions
{
    public static void RegisterPlayedEpisodeBackgroundMusicMasters(UserStoryLogSetting self, int episodeId, StoryType storyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x23 == 0) goto B17;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterEpisodeBackgroundMusics(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B13:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

}
