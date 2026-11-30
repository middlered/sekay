// Sekai.CardFrameView
namespace Sekai;

class CardFrameView
{
    public CardFrameView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static string GetFrameSuffixName(CardRarityType rarityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        return Result();
    }

    private static string GetSizeSuffixName(CardFrameView.SizeType size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #4
        return Result();
    }

    public void Refresh(MasterCard card)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.CardFrameView.RefreshFrame);

    B2:
        UnresolvedCall();
    }

    public void RefreshFrame(CardRarityType rarity)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w20 == 0) goto B11;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        if (x21 == 0) goto B32;
        System.Text.StringBuilder.Append(/* … */);
        goto B21;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B13:
        if (w8 == 0) goto B30;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        TailCall(Sekai.CardFrameView.SetActiveFrame);

    B20:
        if (x21 == 0) goto B32;

    B21:
        System.Text.StringBuilder.Append(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        // cmp w22, #4
        System.Text.StringBuilder.Append(/* … */);
        CardFrameView.GetFrameSuffixName(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        // cmp w20, #2
        if (ArmCondition.NE) goto B26;
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B32;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B26:
        if (x19 == 0) goto B32;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B32:
        UnresolvedCall();
    }

    public void SetActiveFrame(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B13:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public bool get_IsLargeSize()
    {
        // cmp w8, #2
        return Result();
    }

}
