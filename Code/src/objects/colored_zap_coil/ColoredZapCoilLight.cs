namespace Floodwaters.Objects;

public class ColoredZapCoilLight : UpdatableAndDeletable, INotifyWhenRoomIsReady, IProvideWarmth {
	private readonly LightSource lightSource;
	public readonly PlacedObject pObj;
	private ColoredZapCoilLightData Data => this.pObj.data as ColoredZapCoilLightData;

	private ColoredZapCoil myCoil;

	float IProvideWarmth.warmth => RainWorldGame.DefaultHeatSourceWarmth * 0.3f;
	Room IProvideWarmth.loadedRoom => this.room;
	float IProvideWarmth.range => 320f;
	Vector2 IProvideWarmth.Position() => this.pObj.pos;

	public ColoredZapCoilLight(Room room, PlacedObject pObj) {
		this.pObj = pObj;
		this.lightSource = new LightSource(this.pObj.pos, environmentalLight: false, this.Data.color, this);
		room.AddObject(this.lightSource);
		this.lightSource.setRad = this.Data.Rad;
		this.lightSource.setAlpha = 1f;
		this.lightSource.affectedByPaletteDarkness = 0.5f;

		if (ModManager.MSC && room.game.IsStorySession && room.world.region.name == "MS" && !room.game.IsMoonHeartActive()) {
			this.lightSource.setAlpha = 0f;
			this.lightSource.setRad = 100f;
		}
	}

	public override void Update(bool eu) {
		base.Update(eu);
		this.lightSource.setPos = this.pObj.pos;
		this.lightSource.color = this.Data.color;
		this.lightSource.setRad = this.Data.Rad;

		if (this.myCoil != null) {
			float num = Mathf.Lerp(1f, 0.85f, this.myCoil.smoothDisruption * Random.value) * this.myCoil.turnedOn;
			this.lightSource.setAlpha = Mathf.Pow(num, 0.8f);
			this.lightSource.setRad *= Mathf.Lerp(0.5f, 1f, num);
		}
	}

	public void ShortcutsReady() {
	}

	public void AIMapReady() {
		for (int i = 0; i < this.room.updateList.Count; i++) {
			if (this.myCoil != null) {
				break;
			}
			if (this.room.updateList[i] is ColoredZapCoil coil && coil.GetFloatRect.Vector2Inside(this.pObj.pos)) {
				this.myCoil = coil;
			}
		}
	}
}