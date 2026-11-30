// Sekai.Core.CharacterModel.AnotherCharacterSetup
namespace Sekai.Core;

class CharacterModel.AnotherCharacterSetup
{
    public AnotherCharacterSetup(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #7
        if (ArmCondition.NE) goto B6;
        goto B7;

    B3:
        // cmp w22, #6
        if (ArmCondition.NE) goto B5;
        goto B7;

    B5:
        if (x20 == 0) goto B8;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(out GameObject face, out GameObject body, out GameObject hair, out GameObject hip, out GameObject headJoint, out Transform positionNote, out float characterHeight, AsyncCallback callback, object object)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public virtual void EndInvoke(out GameObject face, out GameObject body, out GameObject hair, out GameObject hip, out GameObject headJoint, out Transform positionNote, out float characterHeight, IAsyncResult result)
    {
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public virtual void Invoke(out GameObject face, out GameObject body, out GameObject hair, out GameObject hip, out GameObject headJoint, out Transform positionNote, out float characterHeight)
    {
        TailJumpIndirect(x9);
    }

}
