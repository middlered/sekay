// Sekai.Mysekai.HUD.GridFactory
namespace Sekai.Mysekai.HUD;

class GridFactory
{
    private static T Create<T>(string path, Transform parent)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B7:
        if (w8 == 0) goto B19;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(UnityEngine.Object.Instantiate<object>);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public static FloatingGridFace CreateFloatingGridFace(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

    public static FloorLineGridController CreateFloorLineGridController(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

    public static FloorTileGridController CreateFloorTileGridController(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

    public static Grid2DFaceUber CreateGrid2DFaceUber(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

    public static MysekaiGridController CreateGridController(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

    public static GridLine CreateGridLine(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B6;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static WallLineGridController CreateWallLineGridController(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

    public static WallTileGridController CreateWallTileGridController(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.HUD.GridFactory.Create<object>);
    }

}
