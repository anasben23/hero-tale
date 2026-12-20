using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class BattleMap : MonoBehaviour, IPointerClickHandler
{
    public RectTransform marker;
    public Text caption, actionLabel;
    public Button confirm;
    public event Action<Vector2Int,string> BattleChosen;
    public Vector2Int Selected {get; private set;} = new(-1,-1);
    public bool Confirmed {get; private set;}
    [Serializable]
    public class Monster {
        public string title;
        public Rect portraitUV;
        public int health, attack, defense;
        public float seconds;
        public int xp, gold;
        public Drop[] drops=Array.Empty<Drop>();
        public System.Collections.Generic.IEnumerable<Item> RollDrops(){
            foreach(var drop in drops)
                if(UnityEngine.Random.Range(0,100)<drop.chance) yield return drop.item;
        }
    }
    public enum Item { Gel=6, Sprout, Pouch, Dagger, Cloth, Gear, Leaf, Crystal, Acorn, Flower }
    [Serializable]
    public struct Drop {
        public Item item;
        [Range(0,100)] public int chance;
    }
    [Serializable]
    public class Card {
        public Text title,xp,gold;
        public Text[] values;
        public RawImage[] slots;
        public void Show(Monster m){
            title.text=m.title;
            xp.text="XP  "+m.xp;
            gold.text=m.gold.ToString();
            values[0].text=m.health.ToString();
            values[1].text=m.attack.ToString();
            values[2].text=m.defense.ToString();
            values[3].text=m.seconds.ToString("0.#")+"s";
            for(int i=0;i<slots.Length;i++){
                slots[i].enabled=i<m.drops.Length;
                if(slots[i].enabled) slots[i].uvRect=Icon((int)m.drops[i].item);
            }
        }
    }
    public static Rect Icon(int id){
        return new Rect(.026f+.236f*(id%4),.75f-.236f*(id/4),.23f,.23f);
    }
    public Card[] cards;
    public Outline[] borders;

    public GameObject details,hint;
    public Monster Current {get;private set;}
    string enemy;
    [Serializable]
    public class Biome {
        public string title;
        public Texture2D sheet;
        public Monster[] enemies;
    }
    public Biome[] biomes;
    public RawImage[] portraits;
    readonly Monster[] choices=new Monster[2];
    // Painted cells, north to south. Coast tiles use nearby land rosters.
    static readonly string[] terrain={
        "0000000222222222222",
        "0000000222222222222",
        "0000002222222225555",
        "1111113322244555555",
        "1111113344444555555",
        "1111111444444555555",
        "1111111444444555555",
        "1111111544444555555"
    };
    int region;
    void Pick(int slot){
        if(Selected.x<0)return;
        Current=choices[slot];
        enemy=Current.title;
        for(int i=0;i<portraits.Length;i++){
            portraits[i].color=i==slot?Color.white:new Color(.68f,.73f,.8f);
            borders[i].enabled=i==slot;
        }
        caption.text=biomes[region].title;
        Confirmed=false;
        confirm.interactable=true; actionLabel.text="Travel";
    }
    void Awake(){
        confirm.onClick.AddListener(Choose);
        for(int i=0;i<portraits.Length;i++){
            int slot=i;
            portraits[i].GetComponentInParent<Button>(true).onClick.AddListener(()=>Pick(slot));
        }
        Clear();
    }
    public void Clear(){
        Selected=new(-1,-1); Confirmed=false;
        marker.gameObject.SetActive(false); Current=null; details.SetActive(false); hint.SetActive(true);
        caption.text="World Map";
        confirm.interactable=false; actionLabel.text="Travel";
    }
    public void OnPointerClick(PointerEventData e){
        if(e.button!=PointerEventData.InputButton.Left)return;
        var t=(RectTransform)transform;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(t,e.position,e.pressEventCamera,out var p))
            SelectAt(Rect.PointToNormalized(t.rect,p));
    }
    public void SelectAt(Vector2 uv){
        int x=Mathf.Min(18,Mathf.FloorToInt(uv.x*1493/79.35f));
        int y=Mathf.Min(7,Mathf.FloorToInt((1-uv.y)*8));
        if(x==0 && y==0){Clear();return;}
        Selected=new(x,y); Confirmed=false;
        region=terrain[y][x]-'0';
        var biome=biomes[region];
        int first=(x+2*y)%biome.enemies.Length;
        for(int i=0;i<2;i++){
            int index=(first+i*(1+(x+y)%(biome.enemies.Length-1)))%biome.enemies.Length;
            var monster=choices[i]=biome.enemies[index];
            portraits[i].texture=biome.sheet;
            portraits[i].uvRect=monster.portraitUV;
            cards[i].Show(monster);
        }
        details.SetActive(true); hint.SetActive(false);
        Pick(0);
        marker.anchorMin=new(x*79.35f/1493,1-(y+1)/8f);
        marker.anchorMax=new(Mathf.Min(1,(x+1)*79.35f/1493),1-y/8f);
        marker.offsetMin=Vector2.one*2; marker.offsetMax=-Vector2.one*2;
        marker.gameObject.SetActive(true);
    }
    void Choose(){
        if(Confirmed || Selected.x<0)return;
        Confirmed=true; confirm.interactable=false; actionLabel.text="Selected";
        BattleChosen?.Invoke(Selected,enemy);
    }
}






