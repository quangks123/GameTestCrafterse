using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Button showBtn;

    private SpriteRenderer spriteWeaponRenderer;

    [SerializeField]
    private GameObject weapon;

    [SerializeField]
    private GameObject hitPrefab;

    int columns = 3; // số cột frame trong sprite sheet
    int rows = 3;    // số hàng frame
    private Sprite[] frames;

    int numWeapons = 1;

    // Data vừa load từ database về
    private CurrentWeapon[] currentWeapons = new CurrentWeapon[]
    {
        new CurrentWeapon
        (
            1,
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757386421/Bow_qccbud.png",
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757473587/Arrow_ydmjzs.png",
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757480002/effect1_pnlbaf.png",
            false
        ),
        new CurrentWeapon
        (
            2,
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757386418/FireBow_sxs3jb.png",
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757507666/Arrow_rsbtzz.png",
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757481121/explose_fnf7rz.png",
            false
        ),
        new CurrentWeapon
        (
            3,
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757908601/Sword_xpn3er.png",
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757507666/Arrow_rsbtzz.png",
            "https://res.cloudinary.com/dl2rytqvu/image/upload/v1757480002/effect1_pnlbaf.png",
            true
        ),
    };


    // Data sau khi load sprite về
    private WeaponObject[] weaponObjects;


    void Awake()
    {
        spriteWeaponRenderer = weapon.GetComponent<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponObjects = new WeaponObject[currentWeapons.Length];
        showBtn.onClick.AddListener(HandleShowBtnClicked);

        for (int i = 0; i < weaponObjects.Length; i++)
        {
            weaponObjects[i] = new WeaponObject();
            weaponObjects[i].id = currentWeapons[i].id;
            weaponObjects[i].isMelee = currentWeapons[i].isMelee;
            StartCoroutine(LoadSpriteWeapon(currentWeapons[i].imgeUrl, weaponObjects[i]));
            StartCoroutine(LoadSpriteHit(currentWeapons[i].hitUrl, weaponObjects[i]));
            StartCoroutine(LoadSpriteEffect(currentWeapons[i].effectUrl, weaponObjects[i]));
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void HandleShowBtnClicked()
    {
        if (numWeapons > 2)
        {
            numWeapons = 0;
        }
        WeaponObject.Instance = weaponObjects[numWeapons++];

        //Render Weapon
        spriteWeaponRenderer.sprite = WeaponObject.Instance.weaponSprite;
        
        float desiredHeight = WeaponObject.Instance.isMelee ? 1f : 1.5f;
        float spriteHeight = spriteWeaponRenderer.sprite.bounds.size.y;
        float scale = desiredHeight / spriteHeight;
        spriteWeaponRenderer.transform.localScale = new Vector3(-scale, scale, 1);

        //Render RangeHit
        SpriteRenderer spriteHit = hitPrefab.GetComponent<SpriteRenderer>();
        spriteHit.sprite = WeaponObject.Instance.hitSprite;
        //spriteHeight = spriteHit.bounds.size.y;
        //scale = desiredHeight / spriteHeight;
        spriteHit.transform.localScale = new Vector3(0.1f, 0.1f, 1);
    }

    private IEnumerator LoadSpriteWeapon(string imageUrl, WeaponObject weaponObject)
    {
        using (UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(imageUrl))
        {
            yield return uwr.SendWebRequest();

            if (uwr.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(uwr);

                Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                                                 new Vector2(1.1f, 0.5f));
                weaponObject.weaponSprite = newSprite;
            }
            else
            {
                Debug.LogError("Lỗi tải ảnh: " + uwr.error);
            }
        }
    }

    private IEnumerator LoadSpriteHit(string imageUrl, WeaponObject weaponObject)
    {
        using (UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(imageUrl))
        {
            yield return uwr.SendWebRequest();

            if (uwr.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(uwr);

                Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                                                 new Vector2(0.5f, 0.5f));

                weaponObject.hitSprite = newSprite;
            }
            else
            {
                Debug.LogError("Lỗi tải ảnh: " + uwr.error);
            }
        }

    }

    private IEnumerator LoadSpriteEffect(string effectUrl, WeaponObject weaponObject)
    {
        using (UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(effectUrl))
        {
            yield return uwr.SendWebRequest();
            if (uwr.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Load fail: " + uwr.error);
                yield break;
            }

            Texture2D tex = DownloadHandlerTexture.GetContent(uwr);

            frames = SliceSpriteSheet(tex, columns, rows);
            weaponObject.effectSprites = frames;
        }
    }

    private Sprite[] SliceSpriteSheet(Texture2D tex, int cols, int rows)
    {
        int w = tex.width / cols;
        int h = tex.height / rows;
        Sprite[] sprites = new Sprite[cols * rows];

        int index = 0;
        for (int y = rows - 1; y >= 0; y--)
        {
            for (int x = 0; x < cols; x++)
            {
                Rect rect = new Rect(x * w, y * h, w, h);
                sprites[index++] = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), 100f);
            }
        }
        return sprites;
    }
}
