// Sekai.Streaming.MessageBox
namespace Sekai.Streaming;

class MessageBox
{
    static MessageBox()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public MessageBox()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static MessageBox CreateInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B4;
        // cmp x8, x1
        if (ArmCondition.NE) goto B33;

    B4:
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B37;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B8:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B37:

    B28:
        return Result();

    B11:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.DontDestroyOnLoad(/* … */);
        if (x19 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        if (x20 == 0) goto B32;
        UnityEngine.Canvas.set_sortingOrder(/* … */);

    B17:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B28;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B21:
        if (x19 == 0) goto B32;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (w8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B25:
        if (w8 == 0) goto B31;

    B26:
        if (x0 == 0) goto B32;

    B41:
        UnityEngine.GameObject.SetActive(/* … */);
        goto B28;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B31:
        UnresolvedCall();
        if (x0 != 0) goto B41;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public void OnClickedButton1()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void OnClickedButton2()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void OnClickedButton3()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public MessageBox SetColor(Color color)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x20 == 0) goto B3;
        CallIndirect(x9);
        return Result();

    B3:
        UnresolvedCall();
    }

    public MessageBox SetDefaultColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B14;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x21 != 0) goto B10;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x21 == 0) goto B12;

    B10:
        CallIndirect(x9);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static void ShowError(string message, string buttonText = "OK", Action action)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B13;

    B11:
        _ = Streaming.MessageBox.Instance;
        if (w9 == 0) goto B14;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B13:
        UnresolvedCall();
        _ = Streaming.MessageBox.Instance;
        if (w9 != 0) goto B12;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.Streaming.MessageBox.ShowMessage);
    }

    public static void ShowInformation(string message, string buttonText = "OK", Action action)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B17;

    B15:
        _ = Streaming.MessageBox.Instance;
        if (w9 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B17:
        UnresolvedCall();
        _ = Streaming.MessageBox.Instance;
        if (w9 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        TailCall(Sekai.Streaming.MessageBox.ShowMessage);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        goto B11;
    }

    public static void ShowMessage(string message, Color color, string buttonText1 = "YES", string buttonText2 = "NO", string buttonText3 = "CANCEL", Action action1, Action action2, Action action3)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = Streaming.MessageBox.Instance;
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = Streaming.MessageBox.Instance;
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (x26 == 0) goto B13;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x27 == 0) goto B13;
        CallIndirect(x9);
        Streaming.MessageBox.StartShowMessage(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public static void ShowQuery(string message, string buttonText1 = "\u306F\u3044", string buttonText2 = "\u3044\u3044\u3048", Action action1, Action action2)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B17;

    B15:
        _ = Streaming.MessageBox.Instance;
        if (w9 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B17:
        UnresolvedCall();
        _ = Streaming.MessageBox.Instance;
        if (w9 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        TailCall(Sekai.Streaming.MessageBox.ShowMessage);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        goto B11;
    }

    public void StartShowMessage(string message, string buttonText1 = "YES", string buttonText2 = "NO", string buttonText3 = "CANCEL", Action action1, Action action2, Action action3)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B47;

    B41:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B49;

    B44:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        goto B27;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B41;

    B47:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B44;

    B49:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;

    B27:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B30:
        if (x0 == 0) goto B34;
        TailCall(UnityEngine.AudioSource.Play);

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public Action get_Button1Action()
    {
        return Result();
    }

    public Action get_Button2Action()
    {
        return Result();
    }

    public Action get_Button3Action()
    {
        return Result();
    }

    public static Color get_DefaultColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static MessageBox get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B10;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        goto B3;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        Streaming.MessageBox.CreateInstance(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_Visible()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public void set_Button1Action(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_Button2Action(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_Button3Action(Action value)
    {
        TailCall(Unresolved);
    }

    private static void set_DefaultColor(Color value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public void set_Visible(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
