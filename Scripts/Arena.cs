using Godot;

// Размеры пола задают границы перемещения обоих персонажей.
public partial class Arena : MeshInstance3D
{
    [Export] public float Margin { get; set; } = 0.6f;
    public Vector3 ClampPosition(Vector3 point)
    {
        var size = ((PlaneMesh)Mesh).Size;
        var half = new Vector2(size.Y, size.X) / 2 - Vector2.One * Margin;
        return new Vector3(Mathf.Clamp(point.X, -half.X, half.X), 0,
            Mathf.Clamp(point.Z, -half.Y, half.Y));
    }
}
