// Sekai.UI.CustomText
namespace Sekai.UI;

class CustomText
{
    public CustomText()
    {
        TailCall(UnityEngine.UI.Text..ctor);
    }

    public void SetDefaultFontDB()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(UnityEngine.UI.Text.set_font);
    }

    public void SetDefaultFontEB()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(UnityEngine.UI.Text.set_font);
    }

    public void SetText(string value, bool breakSpace = false)
    {
        if ((w2 & (1UL << 0)) != 0) goto B7;
        UITextUtility.ChangeNonBreakingSpace(/* … */);

    B7:
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void SetWordingKey(string key)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetWordingKey(string key, object[] args)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetWordingText(string key)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UI.CustomText.UpdateWordingText);
    }

    public void SetWordingText(string key, object[] args)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UI.CustomText.UpdateWordingText);
    }

    protected override void Start()
    {
        UnityEngine.EventSystems.UIBehaviour.Start(/* … */);
        TailCall(Sekai.UI.CustomText.UpdateWordingText);
    }

    public void UpdateWordingText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x9 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        goto B12;

    B8:
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);

    B12:
        TailJumpIndirect(x3);
    }

    public float get_FontSize()
    {
        _ = UnityEngine.UI.Text.fontSize;
        return Result();
    }

    public float get_PreferredHeight()
    {
        TailJumpIndirect(x2);
    }

    public RectTransform get_RectTransform()
    {
        TailCall(UnityEngine.UI.Graphic.get_rectTransform);
    }

    public string get_Text()
    {
        TailJumpIndirect(x2);
    }

    public bool get_UseWordingKey()
    {
        return Result();
    }

    public string get_WordingKey()
    {
        return Result();
    }

    public void set_FontSize(float value)
    {
        // fcmp s0, s1
        TailCall(UnityEngine.UI.Text.set_fontSize);
    }

    public void set_UseWordingKey(bool value)
    {
        return;
    }

    public void set_WordingKey(string value)
    {
        TailCall(Unresolved);
    }

}
