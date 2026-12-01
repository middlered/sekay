// Sekai.MasterMusic
namespace Sekai;

class MasterMusic
{
    public MasterMusic()
    {
        TailCall(System.Object..ctor);
    }

    public MusicCategory[] get_Categories()
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B22;

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        goto B28;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B20;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.IsMusicCategoriesMasterAvailable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetPublishedMusicCategoryNames(/* … */);
        if (x0 == 0) goto B17;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B28:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B30:
        if (w8 == 0) goto B35;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B36:
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
    }

    public DateTime get_PublishedTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

    public DateTime get_ReleasedTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

}
