using BepInEx;
using Jint;
using Jint.Native;
using Jint.Native.Function;
using Jint.Native.Json;
using Jint.Runtime.Descriptors;
using Jint.Runtime.Interop;

namespace Marioalexsan.AtlyssJint;

[BepInPlugin(ModInfo.GUID, ModInfo.NAME, ModInfo.VERSION)]
public class AtlyssJintPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("Jint dependency should now be available.");
    }
}