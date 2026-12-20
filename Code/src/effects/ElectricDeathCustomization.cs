using Floodwaters.Objects;

namespace Floodwaters.Effects;

public class CustomElectricDeath : UpdatableAndDeletable, IDrawable, INotifyWhenRoomIsReady {
	private static Color GetColor(RoomSettings.RoomEffect effect) {
		return new Color(
			effect.GetAmount(0),
			effect.GetAmount(1),
			effect.GetAmount(2)
		);
	}

	public class LightFlash {
		public CustomElectricDeath owner;

		public int sprite;

		public Vector2 pos;

		public float lifeTime;

		public float rad;

		public float life;

		public float lastLife;

		public LightFlash(CustomElectricDeath owner, int sprite) {
			this.owner = owner;
			this.sprite = sprite;
		}

		public void Reset() {
			this.pos.x = this.owner.room.game.rainWorld.screenSize.x * UnityEngine.Random.value;
			this.pos.y = this.owner.room.game.rainWorld.screenSize.y * UnityEngine.Random.value;
			this.lifeTime = Mathf.Lerp(3f, Mathf.Lerp(34f, 12f, this.owner.Intensity), UnityEngine.Random.value);
			this.rad = Mathf.Lerp(40f, 800f, UnityEngine.Random.value * Mathf.Lerp(0.5f, 1f, this.owner.Intensity));
			this.life = 1f;
			this.lastLife = 1f;
		}

		public void Update() {
			if (this.life <= 0f && this.lastLife <= 0f) {
				this.Reset();
				return;
			}
			this.lastLife = this.life;
			this.life = Mathf.Max(0f, this.life - 1f / this.lifeTime);
		}

		public void Draw(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) {
			sLeaser.sprites[this.sprite].x = this.pos.x;
			sLeaser.sprites[this.sprite].y = this.pos.y;
			float num = Mathf.Lerp(this.lastLife, this.life, timeStacker);
			sLeaser.sprites[this.sprite].scale = Mathf.Lerp(0.5f, 1f, Mathf.Sin(num * (float) Math.PI)) * Mathf.Lerp(0.8f, 1.2f, UnityEngine.Random.value) * this.rad / 8f;
			sLeaser.sprites[this.sprite].alpha = Mathf.Sin(num * (float) Math.PI) * Mathf.Lerp(0.6f, 1f, UnityEngine.Random.value) * 0.6f * this.owner.Intensity;
		}
	}

	public class SparkFlash : CosmeticSprite {
		public float size;
		public float life;
		public float lastLife;
		public float lifeTime;
		private readonly Color color;

		public SparkFlash(Vector2 pos, float size, Color color) {
			base.pos = pos;
			this.lastPos = pos;
			this.size = size;
			this.life = 1f;
			this.lastLife = 1f;
			this.lifeTime = Mathf.Lerp(2f, 16f, size * UnityEngine.Random.value);
			this.color = color;
		}

		public override void Update(bool eu) {
			this.room.AddObject(new Spark(this.pos, Custom.RNV() * (60f * UnityEngine.Random.value), this.color, null, 4, 50));
			if (this.life <= 0f && this.lastLife <= 0f) {
				this.Destroy();
				return;
			}
			this.lastLife = this.life;
			this.life = Mathf.Max(0f, this.life - 1f / this.lifeTime);
		}

		public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) {
			sLeaser.sprites = new FSprite[3];
			sLeaser.sprites[0] = new FSprite("Futile_White") {
				shader = rCam.room.game.rainWorld.Shaders["LightSourceBothSides"],
				color = this.color
			};
			sLeaser.sprites[1] = new FSprite("Futile_White") {
				shader = rCam.room.game.rainWorld.Shaders["FlatLightBothSides"],
				color = this.color
			};
			sLeaser.sprites[2] = new FSprite("Futile_White") {
				shader = rCam.room.game.rainWorld.Shaders["FlareBombBothSides"],
				color = this.color
			};
			this.AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("Water"));
		}

		public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) {
			base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
			float num = Mathf.Lerp(this.lastLife, this.life, timeStacker);
			for (int i = 0; i < 3; i++) {
				sLeaser.sprites[i].x = this.pos.x - camPos.x;
				sLeaser.sprites[i].y = this.pos.y - camPos.y;
			}
			float num2 = Mathf.Lerp(20f, 120f, Mathf.Pow(this.size, 1.5f));
			sLeaser.sprites[0].scale = Mathf.Pow(Mathf.Sin(num * (float) Math.PI), 0.5f) * Mathf.Lerp(0.8f, 1.2f, UnityEngine.Random.value) * num2 * 4f / 8f;
			sLeaser.sprites[0].alpha = Mathf.Pow(Mathf.Sin(num * (float) Math.PI), 0.5f) * Mathf.Lerp(0.6f, 1f, UnityEngine.Random.value);
			sLeaser.sprites[1].scale = Mathf.Pow(Mathf.Sin(num * (float) Math.PI), 0.5f) * Mathf.Lerp(0.8f, 1.2f, UnityEngine.Random.value) * num2 * 4f / 8f;
			sLeaser.sprites[1].alpha = Mathf.Pow(Mathf.Sin(num * (float) Math.PI), 0.5f) * Mathf.Lerp(0.6f, 1f, UnityEngine.Random.value) * 0.2f;
			sLeaser.sprites[2].scale = Mathf.Lerp(0.5f, 1f, Mathf.Sin(num * (float) Math.PI)) * Mathf.Lerp(0.8f, 1.2f, UnityEngine.Random.value) * num2 / 8f;
			sLeaser.sprites[2].alpha = Mathf.Sin(num * (float) Math.PI) * UnityEngine.Random.value;
		}
	}

	private readonly RoomSettings.RoomEffect strengthEffect;
	private readonly RoomSettings.RoomEffect customizationEffect;

	public List<IntVector2> closeToWallTiles;

	public LightFlash[] flashes;

	public Vector3 color;

	public Vector3 lastColor;

	public Vector3 getToColor;

	private float sin;

	private float lastSin;

	public DisembodiedDynamicSoundLoop soundLoop;

	public DisembodiedDynamicSoundLoop soundLoop2;

	private RainCycle Cycle => this.room.game.world.rainCycle;

	public float Intensity {
		get {
			if (ModManager.MSC && this.room != null && this.room.game.IsStorySession && this.room.game.StoryCharacter == MoreSlugcatsEnums.SlugcatStatsName.Sofanthiel) {
				return Mathf.Max(this.customizationEffect.GetAmount(3), this.strengthEffect.amount * Mathf.Pow(Mathf.InverseLerp(this.Cycle.cycleLength - 400, this.Cycle.cycleLength + 1200, this.Cycle.timer), 2.2f));
			}

			if (ModManager.PrecycleModule && this.Cycle.preTimer > 0) {
				float num = Mathf.Clamp(Mathf.Log(this.Cycle.preTimer / (float) this.Cycle.maxPreTimer + 0.1f) + 1f, 0f, 1f);
				float a = Mathf.Lerp(num * 0.4f, Mathf.Clamp(this.Cycle.preCycleRain_Intensity, 0f, 2f) / 1.3f, 0.7f) * num;
				float b = Mathf.Pow(Mathf.InverseLerp(this.Cycle.cycleLength - 400, this.Cycle.cycleLength + 1200, this.Cycle.timer), 2.2f);
				return Mathf.Max(this.customizationEffect.GetAmount(3), this.strengthEffect.amount * Mathf.Max(a, b));
			}

			return Mathf.Max(this.customizationEffect.GetAmount(3), this.strengthEffect.amount * Mathf.Pow(Mathf.InverseLerp(this.Cycle.cycleLength - 400, this.Cycle.cycleLength + 1200, this.Cycle.timer), 2.2f));
		}
	}

	public CustomElectricDeath(RoomSettings.RoomEffect strengthEffect, RoomSettings.RoomEffect customizationEffect, Room room) {
		this.room = room;
		this.strengthEffect = strengthEffect;
		this.customizationEffect = customizationEffect;
		this.flashes = new LightFlash[9];
		for (int i = 0; i < this.flashes.Length; i++) {
			this.flashes[i] = new LightFlash(this, i);
		}
	}

	public override void Update(bool eu) {
		base.Update(eu);
		if (this.Intensity == 0f) {
			return;
		}
		if (this.soundLoop == null) {
			this.soundLoop = new DisembodiedDynamicSoundLoop(this) {
				sound = SoundID.Death_Lightning_Heavy_Lightning_LOOP,
				Volume = 0f
			};
		}
		else {
			this.soundLoop.Update();
			this.soundLoop.Volume = this.Intensity;
		}
		if (this.soundLoop2 == null) {
			this.soundLoop2 = new DisembodiedDynamicSoundLoop(this) {
				sound = SoundID.Death_Lightning_Early_Sizzle_LOOP,
				Volume = 0f
			};
		}
		else {
			this.soundLoop2.Update();
			this.soundLoop2.Volume = Mathf.Pow(this.Intensity, 0.1f) * Mathf.Lerp(0.5f + 0.5f * Mathf.Sin(this.sin * (float) Math.PI * 2f), 0f, Mathf.Pow(this.Intensity, 8f));
		}
		this.lastSin = this.sin;
		this.sin += this.Intensity * 0.1f;
		if (this.closeToWallTiles != null && this.closeToWallTiles.Count > 0 && this.room.BeingViewed && UnityEngine.Random.value < Mathf.InverseLerp(1000f, 9120f, this.room.TileWidth * this.room.TileHeight) * this.Intensity) {
			IntVector2 pos = this.closeToWallTiles[UnityEngine.Random.Range(0, this.closeToWallTiles.Count)];
			Vector2 pos2 = this.room.MiddleOfTile(pos) + new Vector2(Mathf.Lerp(-10f, 10f, UnityEngine.Random.value), Mathf.Lerp(-10f, 10f, UnityEngine.Random.value));
			float num = UnityEngine.Random.value * this.Intensity;
			if (this.room.ViewedByAnyCamera(pos2, 50f)) {
				this.room.AddObject(new SparkFlash(pos2, num, GetColor(this.customizationEffect)));
			}
			this.room.PlaySound(SoundID.Death_Lightning_Spark_Spontaneous, pos2, num, 1f);
		}
		for (int i = 1; i < this.flashes.Length; i++) {
			this.flashes[i].Update();
		}
		this.lastColor = this.color;
		this.color = Vector3.Lerp(this.color, this.getToColor, UnityEngine.Random.value * 0.3f);
		if (UnityEngine.Random.value < 1f / 3f) {
			this.getToColor.x = UnityEngine.Random.value;
		}
		else if (UnityEngine.Random.value < 1f / 3f) {
			this.getToColor.y = UnityEngine.Random.value;
		}
		else if (UnityEngine.Random.value < 1f / 3f) {
			this.getToColor.z = UnityEngine.Random.value;
		}

		if (!(this.Intensity > 0.5f && UnityEngine.Random.value < Custom.LerpMap(this.Intensity, 0.5f, 1f, 0f, 0.5f))) {
			return;
		}

		for (int j = 0; j < this.room.physicalObjects.Length; j++) {
			for (int k = 0; k < this.room.physicalObjects[j].Count; k++) {
				for (int l = 0; l < this.room.physicalObjects[j][k].bodyChunks.Length; l++) {
					if (!(UnityEngine.Random.value < Custom.LerpMap(this.Intensity, 0.5f, 1f, 0f, 0.5f)) || this.room.physicalObjects[j][k].bodyChunks[l].ContactPoint.x == 0 && this.room.physicalObjects[j][k].bodyChunks[l].ContactPoint.y == 0 && (!this.room.GetTile(this.room.physicalObjects[j][k].bodyChunks[l].pos).AnyBeam || ModManager.PrecycleModule && this.Cycle.preTimer > 0)) {
						continue;
					}
					float num2 = Mathf.Pow(UnityEngine.Random.value, 0.9f) * Mathf.InverseLerp(0.5f, 1f, this.Intensity);
					this.room.AddObject(new SparkFlash(this.room.physicalObjects[j][k].bodyChunks[l].pos + this.room.physicalObjects[j][k].bodyChunks[l].rad * this.room.physicalObjects[j][k].bodyChunks[l].ContactPoint.ToVector2(), Mathf.Pow(num2, 0.5f), GetColor(this.customizationEffect)));
					Vector2 vector = -(this.room.physicalObjects[j][k].bodyChunks[l].ContactPoint.ToVector2() + Custom.RNV()).normalized;
					vector *= 22f * num2 / this.room.physicalObjects[j][k].bodyChunks[l].mass;
					this.room.physicalObjects[j][k].bodyChunks[l].vel += vector;
					this.room.PlaySound(SoundID.Death_Lightning_Spark_Object, this.room.physicalObjects[j][k].bodyChunks[l], loop: false, num2, 1f);
					if (this.room.physicalObjects[j][k] is Creature) {
						float damage = num2 * 1.8f;
						if (this.Cycle.TimeUntilRain <= -1500 && this.Intensity >= 0.5f) {
							damage = Mathf.Pow(UnityEngine.Random.value, 0.9f) * 2f;
						}
						else if (ModManager.PrecycleModule && this.Cycle.preTimer > 0) {
							damage = 0f;
						}
						(this.room.physicalObjects[j][k] as Creature).Violence(null, null, this.room.physicalObjects[j][k].bodyChunks[l], null, Creature.DamageType.Electric, damage, num2 * 40f);
					}
					if (ModManager.DLCShared && this.room.physicalObjects[j][k] is ElectricSpear) {
						if ((this.room.physicalObjects[j][k] as ElectricSpear).abstractSpear.electricCharge == 0) {
							(this.room.physicalObjects[j][k] as ElectricSpear).Recharge();
						}
						else {
							(this.room.physicalObjects[j][k] as ElectricSpear).ExplosiveShortCircuit();
						}
					}
				}
			}
		}
	}

	public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) {
		sLeaser.sprites = new FSprite[this.flashes.Length];
		for (int i = 0; i < this.flashes.Length; i++) {
			sLeaser.sprites[i] = new FSprite("Futile_White") {
				shader = rCam.room.game.rainWorld.Shaders["LightSource"]
			};
		}

		sLeaser.containers = new FContainer[1];
		sLeaser.containers[0] = new PropertySquareMesh("FWElectricDeathCustomization", "Futile_White", mpb => {
			mpb.SetColor("_ElectricDeathColor", GetColor(this.customizationEffect));
		}) {
			scaleX = 86.5f * 16f,
			scaleY = 50f * 16f,
		};

		this.AddToContainer(sLeaser, rCam, null);
	}

	public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) {
		PropertySquareMesh mesh = sLeaser.containers[0] as PropertySquareMesh;
		mesh.x = rCam.room.game.rainWorld.screenSize.x / 2f;
		mesh.y = rCam.room.game.rainWorld.screenSize.y / 2f;
		float alpha = Mathf.Pow(this.Intensity, 0.5f) * Mathf.Lerp(0.5f + 0.5f * Mathf.Sin(Mathf.Lerp(this.lastSin, this.sin, timeStacker) * (float) Math.PI * 2f), 1f, Mathf.Pow(this.Intensity, 4f));
		mesh.Color = new Color(Mathf.Lerp(this.lastColor.x, this.color.x, timeStacker), Mathf.Lerp(this.lastColor.y, this.color.y, timeStacker), Mathf.Lerp(this.lastColor.z, this.color.z, timeStacker), alpha);

		Color color = GetColor(this.customizationEffect);
		for (int i = 0; i < this.flashes.Length; i++) {
			this.flashes[i].Draw(sLeaser, rCam, timeStacker, camPos);
			sLeaser.sprites[i].color = color;
		}

		if (this.slatedForDeletetion || this.room != rCam.room) {
			sLeaser.CleanSpritesAndRemove();
		}
	}

	public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) {
	}

	public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner) {
		newContatiner ??= rCam.ReturnFContainer("Water");

		foreach (FSprite sprite in sLeaser.sprites) {
			sprite.RemoveFromContainer();
			newContatiner.AddChild(sprite);
		}

		foreach (FContainer container in sLeaser.containers) {
			container.RemoveFromContainer();
			newContatiner.AddChild(container);
		}
	}

	public void ShortcutsReady() {
	}

	public void AIMapReady() {
		this.closeToWallTiles = [];
		for (int i = 0; i < this.room.TileWidth; i++) {
			for (int j = 0; j < this.room.TileHeight; j++) {
				if (this.room.aimap.getTerrainProximity(i, j) == 1) {
					this.closeToWallTiles.Add(new IntVector2(i, j));
				}
			}
		}
	}
}