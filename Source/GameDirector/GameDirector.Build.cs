// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class GameDirector : ModuleRules
{
	public GameDirector(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"GameDirector",
			"GameDirector/Variant_Platforming",
			"GameDirector/Variant_Platforming/Animation",
			"GameDirector/Variant_Combat",
			"GameDirector/Variant_Combat/AI",
			"GameDirector/Variant_Combat/Animation",
			"GameDirector/Variant_Combat/Gameplay",
			"GameDirector/Variant_Combat/Interfaces",
			"GameDirector/Variant_Combat/UI",
			"GameDirector/Variant_SideScrolling",
			"GameDirector/Variant_SideScrolling/AI",
			"GameDirector/Variant_SideScrolling/Gameplay",
			"GameDirector/Variant_SideScrolling/Interfaces",
			"GameDirector/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
