// Sekai.MultiMusicSelectButtonContent
namespace Sekai;

class MultiMusicSelectButtonContent
{
    public MultiMusicSelectButtonContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeEnableDecideButton(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void SetMusicData(MasterMusicAll musicAll, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAll musicAll, MusicDifficulty difficulty)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
