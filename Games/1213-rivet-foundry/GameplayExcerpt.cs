// Rivet Foundry · 铆钉工坊 · Screw.Pin
// 同一颗螺丝可以同时穿过多个板孔，因此会分别连接每块板的刚体。
public void Pin(BoardScrewHole boardScrewHole, List<PlateScrewHole> m_plateScrewHoles)
{
    hingeJoint2Ds = new List<HingeJoint2D>();
    plateScrewHoles = new List<PlateScrewHole>();

    this.boardScrewHole = boardScrewHole;
    plateScrewHoles = m_plateScrewHoles;
    transform.position = boardScrewHole.transform.position;

    foreach (var screwHole in m_plateScrewHoles)
    {
        screwHole.Pin(this);
        HingeJoint2D hingeJoint2D = gameObject.AddComponent<HingeJoint2D>();
        hingeJoint2D.connectedBody = screwHole.Plate.Rigidbody2D;
        hingeJoint2Ds.Add(hingeJoint2D);
    }
}
