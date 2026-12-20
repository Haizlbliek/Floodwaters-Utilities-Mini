using Floodwaters.Registry;

namespace Floodwaters.Effects;

public static class Effects {
	public static void RegisterEffects() {
		EffectRegistry.Register(Enums.ElectricDeathCustomization)
			.AddSlider("Red", 1f)
			.AddSlider("Green", 0f)
			.AddSlider("Blue", 0f)
			.AddSlider("Constant Amount", 0f);
	}

	public static void Initialize() {
		RegisterEffects();

		On.RoomSettings.RoomEffect.GetSliderCount += On_RoomEffect_GetSliderCount;
		On.RoomSettings.RoomEffect.GetSliderName += On_RoomEffect_GetSliderName;
		On.RoomSettings.RoomEffect.GetSliderDefault += On_RoomEffect_GetSliderDefault;

		On.DevInterface.RoomSettingsPage.Refresh += On_RoomSettingsPage_Refresh;
		On.DevInterface.RoomSettingsPage.DevEffectGetCategoryFromEffectType += On_RoomSettingsPage_DevEffectGetCategoryFromEffectType;
		On.RoomCamera.ApplyPalette += On_RoomCamera_ApplyPalette;
		On.Room.Loaded += On_Room_Loaded;
		On.Room.AddObject += On_Room_AddObject;
		On.RoomPreprocessor.DecompressStringToAImaps += a;
		On.DeathFallGraphic.RoomRequiresDeathFall += On_DeathFallGraphic_RoomRequiresDeathFall;
		On.BodyChunk.Update += On_BodyChunk_Update;

		EoCFanSpeed.Initialize();
		Hypothermia.Initialize();
		WaterEffects.Initialize();
		SKLightningSaturation.Initialize();
		RainRotation.Initialize();
	}

	public static void Cleanup() {
		On.RoomSettings.RoomEffect.GetSliderCount -= On_RoomEffect_GetSliderCount;
		On.RoomSettings.RoomEffect.GetSliderName -= On_RoomEffect_GetSliderName;
		On.RoomSettings.RoomEffect.GetSliderDefault -= On_RoomEffect_GetSliderDefault;

		On.DevInterface.RoomSettingsPage.Refresh -= On_RoomSettingsPage_Refresh;
		On.DevInterface.RoomSettingsPage.DevEffectGetCategoryFromEffectType -= On_RoomSettingsPage_DevEffectGetCategoryFromEffectType;
		On.RoomCamera.ApplyPalette -= On_RoomCamera_ApplyPalette;
		On.Room.Loaded -= On_Room_Loaded;
		On.Room.AddObject -= On_Room_AddObject;
		On.RoomPreprocessor.DecompressStringToAImaps -= a;
		On.DeathFallGraphic.RoomRequiresDeathFall -= On_DeathFallGraphic_RoomRequiresDeathFall;
		On.BodyChunk.Update -= On_BodyChunk_Update;

		EoCFanSpeed.Cleanup();
		Hypothermia.Cleanup();
		WaterEffects.Cleanup();
		SKLightningSaturation.Cleanup();
		RainRotation.Cleanup();
	}

	private static int On_RoomEffect_GetSliderCount(On.RoomSettings.RoomEffect.orig_GetSliderCount orig, RoomSettings.RoomEffect.Type type) {
		if (EffectRegistry.TryGetRegistration(type, out EffectRegistry registration)) {
			return registration.SliderCount;
		}

		return orig(type);
	}

	private static string On_RoomEffect_GetSliderName(On.RoomSettings.RoomEffect.orig_GetSliderName orig, RoomSettings.RoomEffect.Type type, int index) {
		if (EffectRegistry.TryGetRegistration(type, out EffectRegistry registration)) {
			return registration.SliderName(index);
		}

		return orig(type, index);
	}

	private static float On_RoomEffect_GetSliderDefault(On.RoomSettings.RoomEffect.orig_GetSliderDefault orig, RoomSettings.RoomEffect.Type type, int index) {
		if (EffectRegistry.TryGetRegistration(type, out EffectRegistry registration)) {
			return registration.SliderDefault(index);
		}

		return orig(type, index);
	}

	private static void On_RoomSettingsPage_Refresh(On.DevInterface.RoomSettingsPage.orig_Refresh orig, RoomSettingsPage self) {
		orig(self);

		RefreshEffects(self.RoomSettings.room);
	}

	private static CreatureSpecificAImap[] a(On.RoomPreprocessor.orig_DecompressStringToAImaps orig, string s, AImap aimap) {
		return orig(null, aimap);
	}

	private static RoomSettingsPage.DevEffectsCategories On_RoomSettingsPage_DevEffectGetCategoryFromEffectType(On.DevInterface.RoomSettingsPage.orig_DevEffectGetCategoryFromEffectType orig, RoomSettingsPage self, RoomSettings.RoomEffect.Type type) {
		if (Enums.Has(type) || RestrictedEnums.Has(type))
			return Enums.FloodwatersEffectCategory;

		return orig(self, type);
	}

	private static void On_RoomCamera_ApplyPalette(On.RoomCamera.orig_ApplyPalette orig, RoomCamera self) {
		orig(self);

		if (self.room?.roomSettings == null) {
			return;
		}

		float bloom = self.room.roomSettings.GetEffectAmount(RoomSettings.RoomEffect.Type.Bloom);
		float lightBurn = self.room.roomSettings.GetEffectAmount(RoomSettings.RoomEffect.Type.LightBurn);
		float skyAndLightBloom = self.room.roomSettings.GetEffectAmount(RoomSettings.RoomEffect.Type.SkyAndLightBloom);
		float skyBloom = self.room.roomSettings.GetEffectAmount(RoomSettings.RoomEffect.Type.SkyBloom);
		float bloomValue = 0f;

		if (bloom > 0f) {
			Shader.SetGlobalInt(Assets.ShadPropFWBloomType, 0);
			bloomValue = bloom;
		} else if (skyAndLightBloom > 0f) {
			Shader.SetGlobalInt(Assets.ShadPropFWBloomType, 1);
			bloomValue = skyAndLightBloom;
		} else if (lightBurn > 0f) {
			Shader.SetGlobalInt(Assets.ShadPropFWBloomType, 2);
			bloomValue = lightBurn;
		} else if (skyBloom > 0f) {
			Shader.SetGlobalInt(Assets.ShadPropFWBloomType, 3);
			bloomValue = skyBloom;
		} else {
			Shader.SetGlobalInt(Assets.ShadPropFWBloomType, -1);
		}

		if (self.room?.roomSettings.GetEffect(Enums.FWFogEffect) != null) {
			self.SetUpFullScreenEffect("Bloom");
			self.fullScreenEffect.shader = Custom.rainWorld.Shaders["FWFog"];
			self.lightBloomAlphaEffect = Enums.FWFogEffect;
			self.lightBloomAlpha = self.room.roomSettings.GetEffectAmount(Enums.FWFogEffect);
			self.fullScreenEffect.color = new Color(
				bloomValue,
				1f,
				1f,
				1f
			);
			self.fullScreenEffect.alpha = self.lightBloomAlpha;
			return;
		}

		if (self.room?.roomSettings.GetEffectAmount(Enums.FWChromaticEffect) > 0f) {
			self.SetUpFullScreenEffect("Bloom");
			self.fullScreenEffect.shader = Custom.rainWorld.Shaders["FWChromatic"];
			self.lightBloomAlphaEffect = Enums.FWChromaticEffect;
			self.lightBloomAlpha = self.room.roomSettings.GetEffectAmount(Enums.FWChromaticEffect);
			return;
		}

		if (self.room?.roomSettings.GetEffectAmount(Enums.FWNoiseEffect) > 0f) {
			self.SetUpFullScreenEffect("Bloom");
			self.fullScreenEffect.shader = Custom.rainWorld.Shaders["FWStatic"];
			self.lightBloomAlphaEffect = Enums.FWNoiseEffect;
			self.lightBloomAlpha = self.room.roomSettings.GetEffectAmount(Enums.FWNoiseEffect);
			return;
		}
	}

	private static void RefreshEffects(Room self) {
		ElectricDeath electricDeath = self.updateList.OfType<ElectricDeath>().FirstOrDefault();
		CustomElectricDeath customElectricDeath = self.updateList.OfType<CustomElectricDeath>().FirstOrDefault();

		RoomSettings.RoomEffect effect = self.roomSettings.effects.FirstOrDefault(x => x.type == Enums.ElectricDeathCustomization);
		if (effect == null) {
			customElectricDeath?.Destroy();
			return;
		}

		electricDeath?.Destroy();

		if (customElectricDeath != null)
			return;

		RoomSettings.RoomEffect strengthEffect = self.roomSettings.GetEffect(RoomSettings.RoomEffect.Type.ElectricDeath);
		if (strengthEffect != null) {
			customElectricDeath = new CustomElectricDeath(strengthEffect, effect, self);
			self.AddObject(customElectricDeath);
		}
	}

	private static void On_Room_Loaded(On.Room.orig_Loaded orig, Room self) {
		orig(self);

		if (self.game == null)
			return;

		if (self.roomSettings.DangerType == Enums.HeatDanger) {
			self.AddObject(new HeatDanger(self));
		}

		RefreshEffects(self);
	}

	private static void On_Room_AddObject(On.Room.orig_AddObject orig, Room self, UpdatableAndDeletable obj) {
		if (obj is ElectricDeath && self.roomSettings.effects.Any(x => x.type == Enums.ElectricDeathCustomization))
			return;

		orig(self, obj);
	}

	private static bool On_DeathFallGraphic_RoomRequiresDeathFall(On.DeathFallGraphic.orig_RoomRequiresDeathFall orig, Room room) {
		if (room.roomSettings.GetEffectAmount(Enums.NoDeathFallGradient) > 0f) {
			return false;
		}

		return orig(room);
	}

	private static void On_BodyChunk_Update(On.BodyChunk.orig_Update orig, BodyChunk self) {
		RoomSettings.RoomEffect effect = self.owner?.room?.roomSettings.GetEffect(Enums.WaterExtraBuoyancy);
		if (effect == null) {
			orig(self);
			return;
		}

		float original = self.owner.buoyancy;
		float scale = Mathf.Pow(3.1623f, effect.amount);
		self.owner.buoyancy = original * scale;
		orig(self);
		self.owner.buoyancy = original;
	}
}