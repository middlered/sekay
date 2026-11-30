// Sekai.Live.MusicVideoPlayerFactory
namespace Sekai.Live;

class MusicVideoPlayerFactory
{
    public MusicVideoPlayerFactory()
    {
        TailCall(System.Object..ctor);
    }

    private static Background3DPlayer CreateBackground3DPlayer(MusicVideoData mvData, Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if (x20 != 0) goto B15;
        goto B20;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        if (x20 == 0) goto B20;

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        goto B10;

    B20:
        UnresolvedCall();
    }

    public static Background3DPlayer CreateCutIn(Transform root, int cutInOrder, MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.MusicVideoPlayerFactory.CreateBackground3DPlayer(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (x21 == 0) goto B6;
        Live.Background3DPlayer.Setup(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static Background3DPlayer CreateMain(Transform root, MusicVideoData mvData)
    {
        Live.MusicVideoPlayerFactory.CreateBackground3DPlayer(/* … */);
        if (x0 == 0) goto B2;
        Live.Background3DPlayer.Setup(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

}
