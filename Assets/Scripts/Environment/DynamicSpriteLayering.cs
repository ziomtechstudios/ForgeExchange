using UnityEngine;
using UnityEngine.Tilemaps;

namespace Com.ZiomtechStudios.ForgeExchange{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class DynamicSpriteLayering : MonoBehaviour
    {
        #region "Private serialized Fields"
        [SerializeField] private SpriteRenderer m_SpriteRend;
        [SerializeField] private Tilemap insideFlooringTileMap;
        [SerializeField] private Tilemap environmentTileMap;
        [SerializeField] private Tilemap underwallTileMap;
        [SerializeField] private Tilemap ornamentsTileMap;
        [SerializeField] private Tilemap waterTileMap;
        [SerializeField] private Tilemap entryExitTileMap;
        [SerializeField] private Tilemap roofingTileMap;
        [SerializeField] private Transform m_SpriteSortPoint;
        [SerializeField] private Transform m_OrnamentSortPoint;
        [SerializeField] private SpriteRenderer m_ShadowSpriteRend;
        [SerializeField] private int playerLayerInside, playerLayerBehindWall, playerLayerHiding, defaultPlayerLayer; 
        [Tooltip("When passing a value for transparency work within the range of 0.0f and 1.0f.")][Range(0.0f, 1.0f)] [SerializeField] private float transparencyVal;
        #endregion
        #region "Getters/Setters"
        public bool IsInside{get{return isInside;}}
        public bool IsBehindWall{get{return isBehindWall;}}
        #endregion
        #region "Private members"
        private GridLayout m_GridLayout;
        private bool isInside, isBehindWall;

        private void ToggleTileMapTransparency(Tilemap targetTileMap)
        {
            Color transparency = new Color(1.00f, 1.00f, 1.00f, transparencyVal);
            if (IsBehindWall)
                targetTileMap.color = Color.Lerp(targetTileMap.color, transparency, 1.00f);
        }
        private void IsPlayerInside()
        {
            isInside = insideFlooringTileMap.GetTile(m_GridLayout.WorldToCell(m_SpriteSortPoint.position)) != null 
                       || roofingTileMap.GetTile(m_GridLayout.WorldToCell(m_OrnamentSortPoint.position)) != null;
        }
        private void ResetTilemapTransparency(Tilemap targetTileMap)
        {
            targetTileMap.color = Color.white;
        }
        private void ChangeSpriteSortOrder(int layer)
        {
            m_ShadowSpriteRend.sortingOrder = layer;
            m_SpriteRend.sortingOrder = layer;
        }
        private void DynamicWallLayering(Collider2D col)
        {
            if (col.CompareTag("underwall"))
            {
                //We are either inside a building with flooring or inside a natural structure that has natural roofing.
                isInside = insideFlooringTileMap.GetTile(m_GridLayout.WorldToCell(m_SpriteSortPoint.position)) != null 
                           || roofingTileMap.GetTile(m_GridLayout.WorldToCell(m_OrnamentSortPoint.position)) != null;
                isBehindWall = !isInside && 
                                 (underwallTileMap.GetTile(m_GridLayout.WorldToCell(m_SpriteSortPoint.position)) !=
                                  null) ||
                                  (entryExitTileMap.GetTile(m_GridLayout.WorldToCell(m_SpriteSortPoint.position)) !=
                                  null);
                //Players feet is on a floor tile so we up against the wall from the inside
                if (isInside)
                {
                    ChangeSpriteSortOrder(playerLayerInside);
                    ToggleTileMapTransparency(ornamentsTileMap);
                    ToggleTileMapTransparency(roofingTileMap);
                }
                //Player is outside and behind a wall
                else if (isBehindWall)
                {
                    ChangeSpriteSortOrder(playerLayerBehindWall);
                    ToggleTileMapTransparency(underwallTileMap);
                    ToggleTileMapTransparency(entryExitTileMap);
                }
                //we are standing behind something hanging on the walls
                else if (ornamentsTileMap.GetTile(m_GridLayout.WorldToCell(m_OrnamentSortPoint.position)) != null)
                    ChangeSpriteSortOrder(playerLayerHiding);
                
                else
                    ChangeSpriteSortOrder(defaultPlayerLayer);
            }
        }
        private void DynamicInteractableLayering(Collider2D col, int layer1, int layer2)
        {
            Vector2 dir = col.transform.position - transform.position;
            m_SpriteRend.sortingOrder = (dir.y > 0 ? layer1 : layer2);
            m_SpriteRend.sortingOrder = m_SpriteRend.sortingOrder;
        }
        private void SortTargetSprite(Collider2D col){
            switch (LayerMask.LayerToName(col.gameObject.layer))
            {
                case"entryway":
                    DynamicWallLayering(col);
                    break;
                case "workstation":
                    DynamicInteractableLayering(col, 3, 2);
                    break;
                case "chest":
                    DynamicInteractableLayering(col, 3, 2);
                    break;
                default:
                    DynamicWallLayering(col);
                    break;
            }
        }
        #endregion
        #region "Public Members/Methods"
        public bool IsObjInWater(){
            return waterTileMap.GetTile(m_GridLayout.WorldToCell(transform.position));
        }
        #endregion
        // Start is called before the first frame update
        void Start()
        {
            m_SpriteRend = GetComponent<SpriteRenderer>();
            m_GridLayout  = GameObject.Find("Grid").GetComponent<GridLayout>();
            insideFlooringTileMap = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_InsideFlooring").gameObject.GetComponent<Tilemap>();
            environmentTileMap = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_environment").gameObject.GetComponent<Tilemap>();
            underwallTileMap = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_underwall").gameObject.GetComponent<Tilemap>();
            entryExitTileMap = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_underwall/tilemap_entry_exit").gameObject.GetComponent<Tilemap>();
            ornamentsTileMap  = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_underwall/tilemap_ornaments").gameObject.GetComponent<Tilemap>();
            waterTileMap = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_environment/tilemap_water").gameObject.GetComponent<Tilemap>();
            roofingTileMap = m_GridLayout.gameObject.transform.Find("Ground Level/tilemap_roofing").gameObject.GetComponent<Tilemap>();
            m_SpriteSortPoint = transform.Find("SpriteSortPos");
            m_OrnamentSortPoint = transform.Find("ornamentSortPoint");
            m_ShadowSpriteRend = transform.Find("Player Shadow").GetComponent<SpriteRenderer>();
        }
        // Called when attached gameObjects collider triggers another gameObject's collider
        void OnTriggerEnter2D(Collider2D col)
        {         
            SortTargetSprite(col);
        }
        void OnTriggerStay2D(Collider2D col)
        {
            SortTargetSprite(col);
        }
        void OnTriggerExit2D(Collider2D col)
        {
            ChangeSpriteSortOrder(defaultPlayerLayer);
            ResetTilemapTransparency(entryExitTileMap);
            ResetTilemapTransparency(underwallTileMap);
            IsPlayerInside();
            if(!IsInside)
                ResetTilemapTransparency(roofingTileMap);
        }
    }
}
