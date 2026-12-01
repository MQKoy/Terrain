using UnityEngine;
public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private float segmentLength = 20f;

    private Sprite square;
    private PhysicsMaterial2D noFriction;
    private float nextX;

    private void Awake()
    {
        Texture2D white = Texture2D.whiteTexture;
        square = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
                               new Vector2(0.5f, 0.5f), white.width);
        noFriction = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };

        nextX = -segmentLength * 0.5f;
        float startX = nextX;

        AddFloor("Start", null);
        AddFloor("Terrain1", MovementSettings.Sticky());
        AddFloor("Gap1", null);
        AddFloor("Terrain2", MovementSettings.Icy());
        AddFloor("Gap2", null);
        AddFloor("Terrain3", MovementSettings.Windy());
        AddFloor("End", null);

        CreateBox("LeftWall", new Vector2(startX - 0.5f, 3f), new Vector2(1f, 8f), Color.gray);
        CreateBox("RightWall", new Vector2(nextX + 0.5f, 3f), new Vector2(1f, 8f), Color.gray);

        CreatePlayer(new Vector2(0f, 1.5f));
    }

    private void AddFloor(string floorName, MovementSettings settings)
    {
        bool isTerrain = settings != null;
        Color colour = isTerrain ? new Color(0.65f, 0.65f, 0.65f) : new Color(0.4f, 0.4f, 0.4f);

        Vector2 position = new Vector2(nextX + segmentLength * 0.5f, -0.5f);
        GameObject floor = CreateBox(floorName, position, new Vector2(segmentLength, 1f), colour);

        if (isTerrain)
            floor.AddComponent<TerrainZone>().settings = settings;

        nextX += segmentLength;
    }

    private GameObject CreateBox(string boxName, Vector2 position, Vector2 size, Color colour)
    {
        GameObject box = new GameObject(boxName);
        box.transform.SetParent(transform);
        box.transform.position = position;
        box.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer spriteRenderer = box.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = square;
        spriteRenderer.color = colour;

        BoxCollider2D boxCollider = box.AddComponent<BoxCollider2D>();
        boxCollider.size = Vector2.one;
        boxCollider.sharedMaterial = noFriction;

        return box;
    }

    private void CreatePlayer(Vector2 position)
    {
        GameObject player = new GameObject("Player");
        player.transform.position = position;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(player.transform, false);
        visual.transform.localScale = new Vector3(1f, 1.6f, 1f);
        SpriteRenderer spriteRenderer = visual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = square;
        spriteRenderer.sortingOrder = 1;

        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.mass = 1f;
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;

        CapsuleCollider2D capsule = player.AddComponent<CapsuleCollider2D>();
        capsule.size = new Vector2(1f, 1.6f);
        capsule.sharedMaterial = noFriction;

        player.AddComponent<TerrainCharacter>();

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 7f;
            mainCamera.gameObject.AddComponent<CameraFollow>().target = player.transform;
        }
    }
}
