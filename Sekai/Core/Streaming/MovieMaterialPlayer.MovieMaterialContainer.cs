// Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer
namespace Sekai.Core.Streaming;

class MovieMaterialPlayer.MovieMaterialContainer
{
    public MovieMaterialContainer()
    {
        TailCall(System.Object..ctor);
    }

    public void Process(Action<int, string, CriManaMovieMaterial> onProcess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x8 == 0) goto B17;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B16;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if (x21 == 0) goto B17;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B17;
        // cmp x22, x9
        if (ArmCondition.HS) goto B18;
        CallIndirect(x8);
        goto B5;

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        if (x8 == 0) goto B12;
        // cmp w20, w9
        if (ArmCondition.HS) goto B14;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CriWare.CriMana.Player.Stop(/* … */);
        if (x8 == 0) goto B12;
        // cmp w20, w9
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B12:
        UnresolvedCall();

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetAssetName(int id, string assetName)
    {
        if ((w1 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w1
        if (ArmCondition.LE) goto B8;
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(Transform parent, Shader shader, int materialCount = 2)
    {
        // Generated implementations: 1, 8 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B28;

    B34:
        // cmp w27, w8
        if (ArmCondition.GE) goto B29;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        // cmp w27, w8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        // cmp w27, w9
        if (ArmCondition.HS) goto B30;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x25 == 0) goto B28;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B38:
        // cmp w27, w8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        // cmp w27, w9
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        if (x24 == 0) goto B28;
        CriWare.CriManaMovieMaterialBase.set_material(/* … */);
        if (x8 == 0) goto B28;
        // cmp w27, w9
        if (ArmCondition.HS) goto B30;
        if (x8 == 0) goto B28;
        if (x25 != 0) goto B43;
        UnresolvedCall();
        CallConstructor<CriWare.CriMana.Player.ShaderDispatchCallback>(/* … */);
        UnresolvedCall();

    B43:
        if (x24 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        // cmp w27, w9
        if (ArmCondition.HS) goto B30;
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_parent(/* … */);
        if (x26 != 0) goto B34;

    B28:
        UnresolvedCall();

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string[] get_AssetNames()
    {
        return Result();
    }

    public bool get_CanPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;

    B4:
        // cmp w21, w23
        if (ArmCondition.GE) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B15;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B14;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B15;
        if (x8 != 0) goto B4;

    B14:
        UnresolvedCall();

    B15:
        // cmp w21, w23
        return Result();
    }

    public bool get_IsEmpty()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp x20, x21
        if (ArmCondition.GE) goto B6;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B6;
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        // cmp x20, x21
        return Result();
    }

    public bool get_IsReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;

    B4:
        // cmp x20, x9
        if (ArmCondition.GE) goto B8;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        if (x8 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:

    B9:
        return Result();

    B10:
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B14;

    B30:
        if (ArmCondition.EQ) goto B28;

    B14:
        if (x8 == 0) goto B7;
        // cmp x20, x9
        if (ArmCondition.HS) goto B29;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x8 == 0) goto B7;
        // cmp x20, x9
        if (ArmCondition.HS) goto B29;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B9;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B30;
        if (x0 == 0) goto B7;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #9
        if (ArmCondition.EQ) goto B30;

    B27:
        return Result();

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public bool get_IsStop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B14;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B13;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #0
        goto B4;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public CriManaMovieMaterial[] get_ManaMovieMaterials()
    {
        return Result();
    }

}
