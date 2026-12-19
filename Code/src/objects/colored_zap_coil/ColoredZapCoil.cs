namespace Floodwaters.Objects;

public class ColoredZapCoil : UpdatableAndDeletable, IDrawable {
	public IntRect rect;
	public bool horizontalAlignment;
	public bool sizeChanged = false;

	private float zapLit;

	public float[,] flicker;

	public float disruption;
	public float smoothDisruption;

	public float lastTurnedOn;
	public float turnedOn;
	public int turnedOffCounter;
	public bool powered;

	public RectangularDynamicSoundLoop soundLoop;
	public RectangularDynamicSoundLoop disruptedLoop;

	public FloatRect GetFloatRect => new FloatRect(this.rect.left * 20f - 2f, this.rect.bottom * 20f - 2f, this.rect.right * 20f + 22f, this.rect.top * 20f + 22f);


	public PlacedObject pObj;
	public ColoredZapCoilData Data => this.pObj.data as ColoredZapCoilData;

	public ColoredZapCoil(Room room, PlacedObject pObj) {
		this.room = room;
		this.pObj = pObj;
		this.powered = true;
		if (ModManager.MSC && room.world.region != null && room.world.region.name == "MS" && !room.game.IsMoonHeartActive()) {
			this.powered = false;
		}
		this.soundLoop = new RectangularDynamicSoundLoop(this, this.GetFloatRect, room) {
			sound = SoundID.Zapper_LOOP
		};
		this.disruptedLoop = new RectangularDynamicSoundLoop(this, this.GetFloatRect, room) {
			Volume = 0f,
			sound = SoundID.Zapper_Disrupted_LOOP
		};
		this.flicker = new float[2, 4];
		this.disruption = -1f;
		this.turnedOn = 1f;
		this.lastTurnedOn = 1f;
		this.Resize(this.Data.Rect);
	}

	private void Resize(IntRect rect) {
		this.rect = rect;
		this.horizontalAlignment = rect.Width > rect.Height;
		this.sizeChanged = true;
	}

	public override void Update(bool eu) {
		base.Update(eu);

		IntRect dataRect = this.Data.Rect;
		if (this.rect.left != dataRect.left || this.rect.right != dataRect.right || this.rect.top != dataRect.top || this.rect.bottom != dataRect.bottom) {
			this.Resize(dataRect);
		}

		this.soundLoop.Update();
		this.disruptedLoop.Update();
		if (this.turnedOn > 0.5f) {
			for (int i = 0; i < this.room.physicalObjects.Length; i++) {
				for (int j = 0; j < this.room.physicalObjects[i].Count; j++) {
					if (ModManager.Watcher && this.room.physicalObjects[i][j] is Creature && ((this.room.physicalObjects[i][j] as Creature).abstractCreature.creatureTemplate.type == WatcherEnums.CreatureTemplateType.BoxWorm || (this.room.physicalObjects[i][j] as Creature).abstractCreature.creatureTemplate.type == WatcherEnums.CreatureTemplateType.FireSprite)) {
						continue;
					}
					for (int k = 0; k < this.room.physicalObjects[i][j].bodyChunks.Length; k++) {
						if ((!this.horizontalAlignment || this.room.physicalObjects[i][j].bodyChunks[k].ContactPoint.y == 0) && (this.horizontalAlignment || this.room.physicalObjects[i][j].bodyChunks[k].ContactPoint.x == 0)) {
							continue;
						}
						Vector2 vector = this.room.physicalObjects[i][j].bodyChunks[k].ContactPoint.ToVector2();
						Vector2 v = this.room.physicalObjects[i][j].bodyChunks[k].pos + vector * (this.room.physicalObjects[i][j].bodyChunks[k].rad + 30f);
						if (this.GetFloatRect.Vector2Inside(v)) {
							this.TriggerZap(this.room.physicalObjects[i][j].bodyChunks[k].pos + vector * this.room.physicalObjects[i][j].bodyChunks[k].rad, this.room.physicalObjects[i][j].bodyChunks[k].rad);
							this.room.physicalObjects[i][j].bodyChunks[k].vel -= (vector * 6f + Custom.RNV() * UnityEngine.Random.value) / this.room.physicalObjects[i][j].bodyChunks[k].mass;
							if (this.room.physicalObjects[i][j] is Creature) {
								(this.room.physicalObjects[i][j] as Creature).Die();
							}
							if (ModManager.DLCShared && this.room.physicalObjects[i][j] is ElectricSpear) {
								(this.room.physicalObjects[i][j] as ElectricSpear).Recharge();
							}
						}
					}
				}
			}
		}
		this.lastTurnedOn = this.turnedOn;
		if (UnityEngine.Random.value < 0.005f) {
			this.disruption = Mathf.Max(this.disruption, UnityEngine.Random.value);
		}
		this.disruption = Mathf.Max(0f, this.disruption - 1f / Mathf.Lerp(70f, 300f, UnityEngine.Random.value));
		this.smoothDisruption = Mathf.Lerp(this.smoothDisruption, this.disruption, 0.2f);
		float num = Mathf.InverseLerp(0.1f, 1f, this.smoothDisruption);
		this.soundLoop.Volume = (1f - num) * this.turnedOn;
		this.disruptedLoop.Volume = num * Mathf.Pow(this.turnedOn, 0.2f);
		for (int l = 0; l < this.flicker.GetLength(0); l++) {
			this.flicker[l, 1] = this.flicker[l, 0];
			this.flicker[l, 3] = Mathf.Clamp(this.flicker[l, 3] + Mathf.Lerp(-1f, 1f, UnityEngine.Random.value) / 10f, 0f, 1f);
			this.flicker[l, 2] += 1f / Mathf.Lerp(70f, 20f, this.flicker[l, 3]);
			this.flicker[l, 0] = Mathf.Clamp(0.5f + this.smoothDisruption * (Mathf.Lerp(0.2f, 0.1f, this.flicker[l, 3]) * Mathf.Sin((float) Math.PI * 2f * this.flicker[l, 2]) + Mathf.Lerp(-1f, 1f, UnityEngine.Random.value) / 20f), 0f, 1f);
		}
		if (UnityEngine.Random.value < this.disruption && UnityEngine.Random.value < 0.0025f) {
			this.turnedOffCounter = UnityEngine.Random.Range(10, 100);
		}
		if (!this.powered) {
			this.turnedOn = Mathf.Max(0f, this.turnedOn - 0.1f);
		}
		if (this.turnedOffCounter > 0) {
			this.turnedOffCounter--;
			if (UnityEngine.Random.value < 0.5f || UnityEngine.Random.value > this.disruption || !this.powered) {
				this.turnedOn = 0f;
			}
			else {
				this.turnedOn = UnityEngine.Random.value;
			}
			if (this.powered) {
				this.turnedOn = Mathf.Lerp(this.turnedOn, 1f, this.zapLit * UnityEngine.Random.value);
			}
			this.smoothDisruption = 1f;
		}
		else if (this.powered) {
			this.turnedOn = Mathf.Min(this.turnedOn + UnityEngine.Random.value / 30f, 1f);
		}
		this.zapLit = Mathf.Max(0f, this.zapLit - 0.1f);
		if (this.room.fullyLoaded) {
			this.disruption = Mathf.Max(this.disruption, this.room.gravity);
		}
		if (!(this.room.roomSettings.GetEffectAmount(RoomSettings.RoomEffect.Type.BrokenZeroG) > 0f)) {
			return;
		}
		int num2;
		if (this.room.world.rainCycle.brokenAntiGrav.to == 1f) {
			num2 = (this.room.world.rainCycle.brokenAntiGrav.progress == 1f) ? 1 : 0;
			if (num2 != 0) {
				goto IL_0739;
			}
		}
		else {
			num2 = 0;
		}
		this.disruption = 1f;
		if (this.powered && UnityEngine.Random.value < 0.2f) {
			this.powered = false;
		}
		goto IL_0739;
	IL_0739:
		if (num2 != 0 && !this.powered && UnityEngine.Random.value < 0.025f) {
			this.powered = true;
		}
	}

	public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) {
		sLeaser.sprites = new FSprite[1];

		TriangleMesh.Triangle[] array = new TriangleMesh.Triangle[6];
		for (int i = 0; i < 6; i++) {
			array[i] = new TriangleMesh.Triangle(i, i + 1, i + 2);
		}
		TriangleMesh mesh = new TriangleMesh("Futile_White", array, customColor: false);
		float num = 0.4f;
		mesh.UVvertices[0] = new Vector2(0f, 0f);
		mesh.UVvertices[1] = new Vector2(1f, 0f);
		mesh.UVvertices[2] = new Vector2(0f, num);
		mesh.UVvertices[3] = new Vector2(1f, num);
		mesh.UVvertices[4] = new Vector2(0f, 1f - num);
		mesh.UVvertices[5] = new Vector2(1f, 1f - num);
		mesh.UVvertices[6] = new Vector2(0f, 1f);
		mesh.UVvertices[7] = new Vector2(1f, 1f);
		sLeaser.sprites[0] = mesh;
		sLeaser.sprites[0].shader = rCam.room.game.rainWorld.Shaders["FlareBomb"];
		sLeaser.sprites[0].color = Color.red;
		this.AddToContainer(sLeaser, rCam, null);

		this.sizeChanged = false;
	}

	public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) {
		if (this.sizeChanged) {
			foreach (FSprite sprite in sLeaser.sprites) {
				sprite.RemoveFromContainer();
			}
			this.InitiateSprites(sLeaser, rCam);
			this.ApplyPalette(sLeaser, rCam, rCam.currentPalette);
		}

		TriangleMesh mesh = sLeaser.sprites[0] as TriangleMesh;

		float num = Mathf.Lerp(this.lastTurnedOn, this.turnedOn, timeStacker);
		float v = Mathf.InverseLerp(0f, 0.5f, this.zapLit) * num;
		mesh.alpha = num;
		mesh.color = Color.Lerp(this.Data.color, Color.white, v);

		Vector2 vector = new Vector2(this.rect.left * 20f, this.rect.bottom * 20f);
		Vector2 vector2 = new Vector2((this.rect.right + 1) * 20f, (this.rect.top + 1) * 20f);
		Vector2 vector3 = new Vector2(this.rect.left * 20f, (this.rect.top + 1) * 20f);
		Vector2 vector4 = new Vector2((this.rect.right + 1) * 20f, this.rect.bottom * 20f);
		float num2 = 120f * num;
		float num3 = 30f;
		float num4 = Mathf.Lerp(this.flicker[0, 1], this.flicker[0, 0], timeStacker);
		float num5 = Mathf.Lerp(this.flicker[1, 1], this.flicker[1, 0], timeStacker);
		if (this.horizontalAlignment) {
			vector.x -= num3;
			vector3.x -= num3;
			vector2.x += num3;
			vector4.x += num3;
			vector.y -= num2 * num4;
			vector4.y -= num2 * num5;
			vector3.y += num2 * num4;
			vector2.y += num2 * num5;
			mesh.MoveVertice(0, vector - camPos);
			mesh.MoveVertice(1, vector3 - camPos);
			mesh.MoveVertice(2, vector + new Vector2(num3, 0f) - camPos);
			mesh.MoveVertice(3, vector3 + new Vector2(num3, 0f) - camPos);
			mesh.MoveVertice(4, vector4 + new Vector2(0f - num3, 0f) - camPos);
			mesh.MoveVertice(5, vector2 + new Vector2(0f - num3, 0f) - camPos);
			mesh.MoveVertice(6, vector4 - camPos);
			mesh.MoveVertice(7, vector2 - camPos);
		}
		else {
			vector.x -= num2 * num4;
			vector3.x -= num2 * num5;
			vector2.x += num2 * num5;
			vector4.x += num2 * num4;
			vector.y -= num3;
			vector4.y -= num3;
			vector3.y += num3;
			vector2.y += num3;
			mesh.MoveVertice(0, vector3 - camPos);
			mesh.MoveVertice(1, vector2 - camPos);
			mesh.MoveVertice(2, vector3 + new Vector2(0f, 0f - num3) - camPos);
			mesh.MoveVertice(3, vector2 + new Vector2(0f, 0f - num3) - camPos);
			mesh.MoveVertice(4, vector + new Vector2(0f, num3) - camPos);
			mesh.MoveVertice(5, vector4 + new Vector2(0f, num3) - camPos);
			mesh.MoveVertice(6, vector - camPos);
			mesh.MoveVertice(7, vector4 - camPos);
		}
		if (this.slatedForDeletetion || this.room != rCam.room) {
			sLeaser.CleanSpritesAndRemove();
		}
	}

	public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) {
	}

	public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner) {
		newContatiner ??= (!(rCam.room.roomSettings.GetEffectAmount(RoomSettings.RoomEffect.Type.WaterLights) > 0f)) ? rCam.ReturnFContainer("Foreground") : rCam.ReturnFContainer("Water");

		for (int i = 0; i < sLeaser.sprites.Length; i++) {
			sLeaser.sprites[i].RemoveFromContainer();
			newContatiner.AddChild(sLeaser.sprites[i]);
		}
	}

	public void TriggerZap(Vector2 zapContact, float massRad) {
		this.room.AddObject(new ZapFlash(zapContact, Mathf.InverseLerp(-0.05f, 15f, massRad), this.Data.color));
		this.disruption = Mathf.Max(this.disruption, Mathf.InverseLerp(-0.05f, 9f, massRad) + UnityEngine.Random.value * 0.5f);
		this.smoothDisruption = this.disruption;
		if (UnityEngine.Random.value < this.disruption && UnityEngine.Random.value < 0.5f) {
			this.turnedOffCounter = UnityEngine.Random.Range(2, 15);
		}
		this.room.PlaySound(SoundID.Zapper_Zap, zapContact, 1f, 1f);
		this.zapLit = 1f;
	}

	public class ZapFlash : CosmeticSprite {
		private LightSource lightSource;

		private float life;
		private float lastLife;
		private float lifeTime;
		private float size;
		private readonly Color color;

		public ZapFlash(Vector2 initPos, float size, Color color) {
			this.size = size;
			this.lifeTime = Mathf.Lerp(1f, 4f, UnityEngine.Random.value) + 2f * size;
			this.life = 1f;
			this.lastLife = 1f;
			this.pos = initPos;
			this.lastPos = initPos;
			this.color = color;
		}

		public override void Update(bool eu) {
			base.Update(eu);
			if (this.lightSource == null) {
				this.lightSource = new LightSource(this.pos, environmentalLight: false, this.color, this);
				this.room.AddObject(this.lightSource);
			}
			this.lastLife = this.life;
			this.life -= 1f / this.lifeTime;
			if (this.lastLife < 0f) {
				this.lightSource?.Destroy();
				this.Destroy();
			}
		}

		public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) {
			sLeaser.sprites = new FSprite[2];
			sLeaser.sprites[0] = new FSprite("Futile_White") {
				color = this.color,
				shader = rCam.room.game.rainWorld.Shaders["FlareBomb"]
			};
			sLeaser.sprites[1] = new FSprite("Futile_White") {
				color = new Color(1f, 1f, 1f),
				shader = rCam.room.game.rainWorld.Shaders["FlatLight"]
			};
			this.AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("Foreground"));
		}

		public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) {
			base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
			float num = Mathf.Lerp(this.lastLife, this.life, timeStacker);
			for (int i = 0; i < 2; i++) {
				sLeaser.sprites[i].x = Mathf.Lerp(this.lastPos.x, this.pos.x, timeStacker) - camPos.x;
				sLeaser.sprites[i].y = Mathf.Lerp(this.lastPos.y, this.pos.y, timeStacker) - camPos.y;
			}
			if (this.lightSource != null) {
				this.lightSource.HardSetRad(Mathf.Lerp(0.25f, 1f, UnityEngine.Random.value * num * this.size) * 2400f);
				this.lightSource.HardSetAlpha(Mathf.Pow(num * UnityEngine.Random.value, 0.4f));
				float v = Mathf.Pow(num * UnityEngine.Random.value, 4f);
				this.lightSource.color = Color.Lerp(this.color, Color.white, v);
			}
			sLeaser.sprites[0].scale = Mathf.Lerp(0.5f, 1f, UnityEngine.Random.value * num * this.size) * 500f / 16f;
			sLeaser.sprites[0].alpha = num * UnityEngine.Random.value;
			sLeaser.sprites[1].scale = Mathf.Lerp(0.5f, 1f, (0.5f + 0.5f * UnityEngine.Random.value) * num * this.size) * 400f / 16f;
			sLeaser.sprites[1].alpha = num * UnityEngine.Random.value;
		}
	}
}