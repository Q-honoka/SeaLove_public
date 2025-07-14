using Mirror;

public class ModeManager : NetworkBehaviour
{
    [SyncVar] public int mode;
    public static int staticMode;

    private void FixedUpdate()
    {
        if (mode == 0)
            mode = staticMode;
    }

    public enum GAMEMODE
    { 
        None,
        collaborationMode,
        BattleMode
    }
}
