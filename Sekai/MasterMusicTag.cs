// Sekai.MasterMusicTag
namespace Sekai;

class MasterMusicTag
{
    public MasterMusicTag()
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

    public MusicTag get_MusicTag()
    {
        return Result();
    }

    private void set_MusicTag(MusicTag value)
    {
        return;
    }

}
