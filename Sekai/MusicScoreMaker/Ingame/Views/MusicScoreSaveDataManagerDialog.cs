// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreSaveDataManagerDialog
{
    public MusicScoreSaveDataManagerDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void DeleteAllMusicScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.persistentDataPath;
        System.IO.Directory.GetFiles(/* … */);
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.persistentDataPath;
        System.IO.Directory.GetFiles(/* … */);
        if (x0 == 0) goto B18;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B8:
        System.IO.File.Delete(/* … */);
        // cmp x28, x8
        if (ArmCondition.LT) goto B8;
        goto B17;
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        // cmp x28, x8
        if (ArmCondition.LT) goto B8;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        goto B20;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDeleteClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.DeleteMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x20 == 0) goto B5;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog.RefreshList);

    B5:
        UnresolvedCall();
    }

    private void OnLoadClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnSaveClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog.RefreshList);

    B8:
        UnresolvedCall();
    }

    private void OnSelectScore(int index)
    {
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.LS) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w9, w19
        if (ArmCondition.LS) goto B7;
        if (x0 == 0) goto B6;
        TMPro.TMP_InputField.set_text(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog.UpdateList);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void RefreshList()
    {
        // Generated implementations: 1, 32 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B50;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        // cmp w10, w9
        if (ArmCondition.LO) goto B58;
        // cmp x8, x1
        if (ArmCondition.NE) goto B58;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x9);

    B33:
        if (x20 != 0) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.LoadMusicScoreNamesEvent>(/* … */);
        if (x21 == 0) goto B50;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B50;

    B37:
        // cmp x28, x8
        if (ArmCondition.GE) goto B51;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        // cmp x28, x9
        if (ArmCondition.HS) goto B57;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B50;
        CallIndirect(x9);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B50;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B50;
        // cmp x28, x9
        if (ArmCondition.HS) goto B57;
        System.String.op_Inequality(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Behaviour.enabled;
        if (x8 != 0) goto B37;

    B50:
        UnresolvedCall();

    B51:
        if (x0 == 0) goto B50;
        // tst w26, #1
        CallIndirect(x9);
        if (x0 == 0) goto B55;
        System.String.StartsWith(/* … */);
        if (x20 != 0) goto B56;
        goto B50;

    B55:
        if (x20 == 0) goto B50;

    B56:
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B26;
        goto B33;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(string lastFileName = "")
    {
        // Generated implementations: 2, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        TMPro.TMP_InputField.set_text(/* … */);
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog.RefreshList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B8:
        UnresolvedCall();
    }

    private void UpdateList(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;

    B4:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B9;
        // cmp w20, w21
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Behaviour.enabled;
        if (x0 != 0) goto B4;

    B9:
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B9;
        // tst w24, #1
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        System.String.StartsWith(/* … */);
        if (x20 != 0) goto B15;
        goto B9;

    B14:
        if (x20 == 0) goto B9;

    B15:
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;
    }

}
