// Sekai.LoginBonusCell
namespace Sekai;

class LoginBonusCell
{
    public LoginBonusCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(bool isLavish = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        if (w20 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B6;
        goto B32;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B10:
        UnityEngine.Object.Destroy(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B26;
        System.Array.Clear(/* … */);
        goto B26;

    B25:

    B26:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetActiveDayView(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetFrameVisible(bool isVisible)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetNext()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetNum(int num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B7;
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    public void SetReceive()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetReceiveAnimation()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UI.UIPartsGetStamp.Play(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
    }

    public void Setup(int resourceboxId, UIPartsThumbnail.Size size = (UIPartsThumbnail.Size)8, LoginBonusCell.ViewType viewType = (LoginBonusCell.ViewType)0, bool isLavish = false)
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
        LoginBonusCell.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B20;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        if (w23 == 0) goto B24;
        // cmp w23, #1
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B30;
        // cmp w9, #1
        if (ArmCondition.LT) goto B20;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x23 == 0) goto B30;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B30;
        goto B15;

    B14:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B15:
        // cmp x9, x10
        if (ArmCondition.GE) goto B20;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x23 == 0) goto B30;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B20:
        return;

    B21:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x23 == 0) goto B30;
        UnresolvedCall();
        if (x1 != 0) goto B29;
        goto B29;

    B24:
        if (x8 == 0) goto B30;
        if (w9 == 0) goto B31;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x19 == 0) goto B30;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);

    B29:
        TailCall(Unresolved);

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public void SkipReceiveAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsGetStamp.Skip);

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        return Result();
    }

    public int get_ResourceBoxId()
    {
        return Result();
    }

    private void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ResourceBoxId(int value)
    {
        return;
    }

}
