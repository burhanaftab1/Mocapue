using UnrealBuildTool;

public class OpenMoCapUE : ModuleRules
{
    public OpenMoCapUE(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(new string[] {
            "Core", "CoreUObject", "Engine",
            "Projects",
            "LiveLinkInterface",
            "AnimationCore",
            "AnimGraphRuntime",
            "Json", "JsonUtilities",
            "Networking", "Sockets"
        });

        PrivateDependencyModuleNames.AddRange(new string[] {
            "LiveLink",
            "SlateCore"
        });

        // Optional third-party toggles; actual integration can be added later.
        PublicDefinitions.Add("OMC_ONNX=0");
        PublicDefinitions.Add("OMC_FREENECT2=0");
    }
}
