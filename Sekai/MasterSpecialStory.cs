// Sekai.MasterSpecialStory
namespace Sekai;

class MasterSpecialStory
{
    public MasterSpecialStory()
    {
        TailCall(System.Object..ctor);
    }

    public MasterSpecialStoryEpisode GetEpisode(int episodeId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public MasterSpecialStoryEpisode GetEpisodeByEpisodeNo(int episodeNo)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool System.IEquatable<Sekai.IMasterStory>.Equals(IMasterStory other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.Object.GetType(/* … */);
        System.Object.GetType(/* … */);
        if (w8 == 0) goto B7;
        System.Type.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        // cmp w20, w0
        return Result();
    }

    public string get_AssetbundleName()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public StoryType get_StoryType()
    {
        return Result();
    }

    public string get_Title()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
