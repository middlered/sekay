// Sekai.UIPartsRewardBox
namespace Sekai;

class UIPartsRewardBox
{
    public UIPartsRewardBox()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnEnable()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Animator.set_speed);

    B3:
        UnresolvedCall();
    }

    public void Play(bool skip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.Animator.set_speed(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Animator.Play);

    B7:
        UnresolvedCall();
    }

    public void SetupSprite(string spriteName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B5:
        if (w8 == 0) goto B22;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UIUtility.GetSharedSprite(/* … */);
        if (x21 == 0) goto B23;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp x19, #0
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UIUtility.GetSharedSprite(/* … */);
        if (x21 == 0) goto B23;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B22:
        UnresolvedCall();
        goto B6;

    B23:
        UnresolvedCall();
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

    public Transform get_RewardRoot()
    {
        return Result();
    }

}
