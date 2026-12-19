namespace Floodwaters.Objects;

public class ColoredZapCoilRepresentation : GridRectObjectRepresentation {
	private ColoredZapCoilData Data => this.pObj.data as ColoredZapCoilData;

	private readonly ColoredZapCoil coil;
	private readonly ColoredZapCoilControlPanel controlPanel;
	private readonly int lineSprite;
	private Vector2 lastPos;

	public ColoredZapCoilRepresentation(DevUI owner, string IDstring, DevUINode parentNode, PlacedObject pObj, string name) : base(owner, IDstring, parentNode, pObj, name) {
		this.controlPanel = new ColoredZapCoilControlPanel(owner, "ColoredZapCoil_Panel", this, new Vector2(0f, 100f));
		this.subNodes.Add(this.controlPanel);
		this.controlPanel.pos = this.Data.panelPos;
		this.fSprites.Add(new FSprite("pixel", true));
		this.lineSprite = this.fSprites.Count - 1;
		owner.placedObjectsContainer.AddChild(this.fSprites[this.lineSprite]);
		this.fSprites[this.lineSprite].anchorY = 0f;
		this.coil = owner.room.updateList.OfType<ColoredZapCoil>().FirstOrDefault(b => b.pObj == pObj);

		if (this.coil == null) {
			this.coil = new ColoredZapCoil(owner.room, pObj);
			owner.room.AddObject(this.coil);
		}
	}

	public override void Refresh() {
		base.Refresh();
		base.MoveSprite(this.lineSprite, this.absPos);
		this.fSprites[this.lineSprite].scaleY = this.controlPanel.pos.magnitude;
		this.fSprites[this.lineSprite].rotation = Custom.VecToDeg(this.controlPanel.pos);
		this.Data.panelPos = this.controlPanel.pos;
		if (this.pObj.pos != this.lastPos) {
			this.lastPos = this.pObj.pos;
		}
	}

	public class ColoredZapCoilControlPanel : Panel {
		public ColoredZapCoilControlPanel(DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos) : base(owner, IDstring, parentNode, pos, new Vector2(250f, 65f), "Colored Zap Coil") {
			this.subNodes.Add(new CoilSlider(owner, "Red_Slider", this, new Vector2(5f, 45f), "Red:"));
			this.subNodes.Add(new CoilSlider(owner, "Green_Slider", this, new Vector2(5f, 25f), "Green:"));
			this.subNodes.Add(new CoilSlider(owner, "Blue_Slider", this, new Vector2(5f, 5f), "Blue:"));
		}

		public class CoilSlider : Slider {
			public CoilSlider(DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, string title) : base(owner, IDstring, parentNode, pos, title, false, 110f) {
			}

			public override void Refresh() {
				base.Refresh();

				ColoredZapCoilData data = (this.parentNode.parentNode as ColoredZapCoilRepresentation).Data;

				if (this.IDstring == "Red_Slider") {
					this.NumberText = Mathf.RoundToInt(data.color.r * 255f).ToString();
					this.RefreshNubPos(data.color.r);
				}
				else if (this.IDstring == "Green_Slider") {
					this.NumberText = Mathf.RoundToInt(data.color.g * 255f).ToString();
					this.RefreshNubPos(data.color.g);
				}
				else if (this.IDstring == "Blue_Slider") {
					this.NumberText = Mathf.RoundToInt(data.color.b * 255f).ToString();
					this.RefreshNubPos(data.color.b);
				}
			}

			public override void NubDragged(float nubPos) {
				ColoredZapCoilData data = (this.parentNode.parentNode as ColoredZapCoilRepresentation).Data;

				if (this.IDstring == "Red_Slider") {
					data.color.r = nubPos;
				}
				else if (this.IDstring == "Green_Slider") {
					data.color.g = nubPos;
				}
				else if (this.IDstring == "Blue_Slider") {
					data.color.b = nubPos;
				}

				this.parentNode.parentNode.Refresh();
				this.Refresh();
			}
		}
	}
}