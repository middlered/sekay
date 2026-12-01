// Sekai.BaseNoteView
namespace Sekai;

class BaseNoteView
{
    protected BaseNoteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual Vector3 CalcNotePosition(ref float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B10;
        goto B20;

    B9:
        CallIndirect(x8);
        if (x23 == 0) goto B20;

    B10:
        // cmp w0, w8
        if (ArmCondition.HS) goto B21;
        if (x21 == 0) goto B20;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 == 0) goto B20;

    B17:
        // cmp w0, w8
        if (ArmCondition.HS) goto B21;
        return Result();

    B19:
        CallIndirect(x8);
        if (x23 != 0) goto B17;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public virtual void Change(Vector2 vector)
    {
        return;
    }

    public virtual void Move()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B58;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B59;

    B8:
        if (x20 == 0) goto B58;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B63;

    B14:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B8;

    B59:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        if (x0 == 0) goto B58;
        TailCall(UnityEngine.Transform.set_localScale);

    B19:

    B63:
        CallIndirect(x8);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        if (x20 == 0) goto B58;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x0 == 0) goto B58;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x20 == 0) goto B58;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B34;
        goto B58;

    B33:
        CallIndirect(x8);
        if (x21 == 0) goto B58;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B41;
        goto B58;

    B40:
        CallIndirect(x8);
        if (x22 == 0) goto B58;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B48;
        goto B58;

    B47:
        CallIndirect(x8);
        if (x23 == 0) goto B58;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B55;
        goto B58;

    B54:
        CallIndirect(x8);
        if (x8 == 0) goto B58;

    B55:
        if (x0 == 0) goto B58;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B58;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        return;

    B58:
        UnresolvedCall();
    }

    public virtual void Setup(Vector2 spawnPosition, Vector2[] judgmentPositions, float noteShowRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (x8 == 0) goto B13;

    B9:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B13;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 != 0) goto B9;

    B13:
        UnresolvedCall();
    }

    public virtual void Spawn(INote note, float posZ)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B29;
        goto B35;

    B28:
        CallIndirect(x8);
        if (x8 == 0) goto B35;

    B29:
        if (x0 == 0) goto B35;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B35;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        LiveUtility.CalcSpriteRendererSize(/* … */);
        if (x19 == 0) goto B35;
        TailCall(UnityEngine.SpriteRenderer.set_size);

    B35:
        UnresolvedCall();
    }

    public virtual void Unspawn()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localScale);

    B5:
        UnresolvedCall();
    }

}
