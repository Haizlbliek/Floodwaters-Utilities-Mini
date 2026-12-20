namespace Floodwaters.Registry;

public class EffectRegistry {
	private static readonly List<EffectRegistry> registrations = [];
	private static readonly Dictionary<RoomSettings.RoomEffect.Type, EffectRegistry> registrationsByType = [];

	public static bool TryGetRegistration(RoomSettings.RoomEffect.Type type, out EffectRegistry registration) {
		if (type.index == -1) {
			registration = null;
			return false;
		}

		return registrationsByType.TryGetValue(type, out registration);
	}

	public static EffectRegistry Register(RoomSettings.RoomEffect.Type type) {
		if (type.index == -1)
			return null;

		if (registrationsByType.ContainsKey(type))
			throw new InvalidOperationException($"Effect type {type} already registered.");

		EffectRegistry registration = new EffectRegistry(type);
		registrations.Add(registration);
		registrationsByType.Add(type, registration);
		return registration;
	}


	public readonly RoomSettings.RoomEffect.Type type;
	private int sliderCount = 0;
	private readonly List<string> sliderNames = [];
	private readonly List<float> sliderDefaults = [];

	public int SliderCount => this.sliderCount;
	public string SliderName(int idx) => this.sliderNames[idx];
	public float SliderDefault(int idx) => this.sliderDefaults[idx];

	private EffectRegistry(RoomSettings.RoomEffect.Type type) {
		this.type = type;
	}

	public EffectRegistry AddSlider(string name, float defaultValue) {
		this.sliderCount++;
		this.sliderNames.Add(name);
		this.sliderDefaults.Add(defaultValue);

		return this;
	}
}