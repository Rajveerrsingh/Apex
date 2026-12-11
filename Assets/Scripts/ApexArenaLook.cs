using System.Collections.Generic;
using UnityEngine;

// A visual pass only: existing colliders and spawn points stay in the scenes.
public sealed class ApexArenaLook : MonoBehaviour
{
    private const string Art = "ApexPolish/";
    private readonly List<Sprite> createdSprites = new List<Sprite>();

    public void Install(int stage, HeroHealth hero, GameObject exit, BossController boss)
    {
        int chapter = (stage - 1) / 3;
        PaintRoom(stage, chapter);
        if (hero != null)
        {
            var body = hero.GetComponent<SpriteRenderer>();
            if (ReplaceActor(body, "hero", new Vector2(0.34f, 0.5f), 0.98f))
            {
                body.color = Color.white;
                // The fire point still spawns every shot. Hide only its white square.
                var muzzle = hero.transform.Find("FirePoint");
                if (muzzle != null && muzzle.TryGetComponent(out SpriteRenderer oldMuzzle))
                    oldMuzzle.enabled = false;
            }
        }

        foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            if (enemy.gameObject.scene != gameObject.scene) continue;
            var sprite = enemy.GetComponent<SpriteRenderer>();
            string art = enemy.Type == EnemyType.Charger ? "charger"
                : enemy.Type == EnemyType.Turret ? "turret" : "drone";
            if (ReplaceActor(sprite, art, new Vector2(0.5f, 0.5f)))
            {
                sprite.color = Color.white;
                if (enemy.Type == EnemyType.Drone) sprite.flipX = true;
            }
        }

        if (boss != null && boss.TryGetComponent(out SpriteRenderer bossSprite))
            if (ReplaceActor(bossSprite, stage == 3 ? "general1" : stage == 6 ? "general2" : "chief",
                new Vector2(0.5f, 0.5f)))
                bossSprite.flipX = true;

        if (exit != null)
            FitProp(exit.GetComponent<SpriteRenderer>(), "exit");
    }

    private void PaintRoom(int stage, int chapter)
    {
        Camera view = Camera.main;
        if (view != null)
            view.backgroundColor = chapter == 0 ? new Color32(8, 17, 24, 255)
                : chapter == 1 ? new Color32(22, 14, 12, 255) : new Color32(14, 11, 23, 255);

        GameObject wallRoot = null;
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            if (root.name == "Walls") wallRoot = root;
            if (root.name.StartsWith("Cover ", System.StringComparison.Ordinal))
                FitProp(root.GetComponent<SpriteRenderer>(), "cover" + (chapter + 1));
        }
        if (wallRoot == null) return;
        SpriteRenderer[] walls = wallRoot.GetComponentsInChildren<SpriteRenderer>();
        if (walls.Length == 0) return;

        Bounds edges = walls[0].bounds;
        for (int i = 1; i < walls.Length; i++) edges.Encapsulate(walls[i].bounds);
        if (edges.size.x <= 0f || edges.size.y <= 0f) return;
        var floor = MakeSprite("floor" + stage, 64f, new Vector2(0.5f, 0.5f));
        if (floor == null) return;

        var art = new GameObject("Apex arena art");
        art.transform.SetParent(transform, false);
        art.transform.position = edges.center;
        art.transform.localScale = new Vector3(
            edges.size.x / floor.bounds.size.x, edges.size.y / floor.bounds.size.y, 1f);
        var renderer = art.AddComponent<SpriteRenderer>();
        renderer.sprite = floor;
        renderer.sharedMaterial = walls[0].sharedMaterial;
        renderer.sortingLayerID = walls[0].sortingLayerID;
        renderer.sortingOrder = -100;
        foreach (var wall in walls) wall.enabled = false;
    }

    private bool ReplaceActor(SpriteRenderer target, string id, Vector2 pivot, float width = 0f)
    {
        if (target == null || target.sprite == null) return false;
        var tex = Resources.Load<Texture2D>(Art + id);
        if (tex == null) return false;
        Vector3 old = target.sprite.bounds.size;
        float ppu = width > 0f ? tex.width / width
            : Mathf.Max(tex.width / Mathf.Max(old.x, 0.001f), tex.height / Mathf.Max(old.y, 0.001f));
        target.sprite = MakeSprite(id, ppu, pivot, tex);
        return true;
    }

    private void FitProp(SpriteRenderer target, string id)
    {
        if (target == null || target.sprite == null) return;
        Vector2 original = target.drawMode == SpriteDrawMode.Simple
            ? (Vector2)target.sprite.bounds.size : target.size;
        var prop = MakeSprite(id, 64f, new Vector2(0.5f, 0.5f));
        if (prop == null) return;
        target.sprite = prop;
        target.drawMode = SpriteDrawMode.Sliced;
        target.size = original;
        target.color = Color.white;
    }

    private Sprite MakeSprite(string id, float pixelsPerUnit, Vector2 pivot, Texture2D source = null)
    {
        if (source == null) source = Resources.Load<Texture2D>(Art + id);
        if (source == null) return null;
        var sprite = Sprite.Create(source, new Rect(0, 0, source.width, source.height), pivot,
            pixelsPerUnit, 0, SpriteMeshType.FullRect);
        createdSprites.Add(sprite);
        return sprite;
    }

    private void OnDestroy()
    {
        foreach (var sprite in createdSprites)
            if (sprite != null) Destroy(sprite);
    }
}
