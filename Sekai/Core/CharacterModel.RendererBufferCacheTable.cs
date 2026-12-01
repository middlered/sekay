// Sekai.Core.CharacterModel.RendererBufferCacheTable
namespace Sekai.Core;

class CharacterModel.RendererBufferCacheTable
{
    public RendererBufferCacheTable()
    {
        TailCall(System.Object..ctor);
    }

    public void Rebuild(Renderer[] renderers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B5:
        UnresolvedCall();
        CallConstructor<Core.CharacterModel.RendererBufferCache>(/* … */);
        if (x24 == 0) goto B18;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B8:
        // cmp w23, w8
        if (ArmCondition.HS) goto B19;
        UnresolvedCall();
        if (x22 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Release()
    {
        if (x22 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B38;

    B3:
        UnresolvedCall();

    B4:
        // cmp w23, w8
        if (ArmCondition.GE) goto B12;

    B38:
        if (x21 == 0) goto B35;
        UnresolvedCall();
        if (x25 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;

    B9:
        if (x0 == 0) goto B35;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B9;
        goto B3;

    B12:
        UnresolvedCall();
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x22 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B16:
        if (x0 == 0) goto B35;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B16;

    B18:
        UnresolvedCall();

    B19:
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x23 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B23:
        if (x0 == 0) goto B35;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B23;

    B25:
        UnresolvedCall();

    B26:
        if (x22 == 0) goto B41;
        UnresolvedCall();
        if (x23 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;

    B30:
        if (x0 == 0) goto B35;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B30;

    B32:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B42:
        return;

    B35:
        UnresolvedCall();
    }

    public CharacterModel.RendererBufferCache get_Acc()
    {
        return Result();
    }

    public CharacterModel.RendererBufferCache get_Body()
    {
        return Result();
    }

    public CharacterModel.RendererBufferCache get_Face()
    {
        return Result();
    }

    public CharacterModel.RendererBufferCache get_Hair()
    {
        return Result();
    }

    public CharacterModel.RendererBufferCache[] get_RendererBufferCaches()
    {
        return Result();
    }

    private void set_Acc(CharacterModel.RendererBufferCache value)
    {
        TailCall(Unresolved);
    }

    private void set_Body(CharacterModel.RendererBufferCache value)
    {
        TailCall(Unresolved);
    }

    private void set_Face(CharacterModel.RendererBufferCache value)
    {
        TailCall(Unresolved);
    }

    private void set_Hair(CharacterModel.RendererBufferCache value)
    {
        TailCall(Unresolved);
    }

    private void set_RendererBufferCaches(CharacterModel.RendererBufferCache[] value)
    {
        TailCall(Unresolved);
    }

}
