using UnityEngine;
using UnityEngine.UI;

public class CameraMover : MonoBehaviour
{
    public Camera cam;

    public bool Overview;

    public static CameraMover me;

    public bool WorldMap;

    public Vector3 campos;

    public float shake;

    public Transform cursor;
    public Image AmmoCircle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        me = this; 
        Time.timeScale = 1;
    }

    void Update(){
        if(Input.GetKeyDown("tab") && TemplatesRooms.me.player.currentRoom.enemyCount <= 0){
            WorldMap = !WorldMap;
        }
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        cursor.localPosition = new Vector3(Input.mousePosition.x - 640, Input.mousePosition.y - 360, 0f);
        if(TemplatesRooms.me.player != null){
        if(TemplatesRooms.me.player.ReloadTimer <= 0){
            //AmmoCircle.fillMethod = Image.FillMethod.Vertical;
            AmmoCircle.fillAmount = Mathf.Lerp(AmmoCircle.fillAmount, (float)((float)TemplatesRooms.me.player.ammo / (float)TemplatesRooms.me.player.stats.MaxAmmo), 0.1f);
        } else {
          //  AmmoCircle.fillMethod = Image.FillMethod.Radial360;
            AmmoCircle.fillAmount = Mathf.Lerp(AmmoCircle.fillAmount, 1f - (float)((float)TemplatesRooms.me.player.ReloadTimer / (float)TemplatesRooms.me.player.stats.MaxReload), 0.25f);
        }
        }
        if(WorldMap){
            float moveX = Input.GetAxisRaw ("Horizontal");
		    float moveY = Input.GetAxisRaw ("Vertical");
		
		    Vector2 moveDir = new Vector2 (moveX, moveY).normalized;

            campos += (Vector3)moveDir;
            transform.position = Vector3.Lerp(transform.position, campos, 0.1f);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 20f, 0.1f);
        } else if(TemplatesRooms.me.shopping){
            
            if(TemplatesRooms.me.LookingAtItem){
                transform.position = Vector3.Lerp(transform.position, Vector3.Lerp(TemplatesRooms.me.ItemLookingAt.position, Vector3.Lerp(new Vector3(TemplatesRooms.me.player.transform.position.x, TemplatesRooms.me.player.transform.position.y, -10f), (Vector3)Camera.main.ScreenToWorldPoint(Input.mousePosition), 0.25f), 0.25f), 0.1f);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 5f, 0.1f);
            } else {
                transform.position = Vector3.Lerp(transform.position, Vector3.Lerp(new Vector3(0, 0, -10f), Vector3.Lerp(new Vector3(TemplatesRooms.me.player.transform.position.x, TemplatesRooms.me.player.transform.position.y, -10f), (Vector3)Camera.main.ScreenToWorldPoint(Input.mousePosition), 0.25f), 0.5f), 0.1f);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 8f, 0.1f);
            }
            campos = transform.position;
            
        } else if(TemplatesRooms.me.player != null){
            if(TemplatesRooms.me.LookingAtItem){
                transform.position = Vector3.Lerp(transform.position, Vector3.Lerp(TemplatesRooms.me.ItemLookingAt.position, Vector3.Lerp(new Vector3(TemplatesRooms.me.player.transform.position.x, TemplatesRooms.me.player.transform.position.y, -10f), (Vector3)Camera.main.ScreenToWorldPoint(Input.mousePosition), 0.25f), 0.25f), 0.1f);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 5f, 0.1f);
            } else {
            transform.position = Vector3.Lerp(transform.position, Vector3.Lerp(new Vector3(TemplatesRooms.me.player.currentRoom.transform.position.x, TemplatesRooms.me.player.currentRoom.transform.position.y, -10f), Vector3.Lerp(new Vector3(TemplatesRooms.me.player.transform.position.x, TemplatesRooms.me.player.transform.position.y, -10f), (Vector3)Camera.main.ScreenToWorldPoint(Input.mousePosition), 0.25f), 0.1f), 0.1f);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, 8f, 0.1f);
            }
            campos = transform.position;
        } else {
            //Time.timeScale = 1f;
            //Debug.Log("XX");
            transform.position = Vector3.Lerp(transform.position, GetAverageRoomPosition() + new Vector3(0, 0, -10f), 0.1f);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, GetFarthestRoom() + 8f, 0.1f);
            campos = transform.position;
        }
        transform.position += (Vector3)Random.insideUnitCircle * shake;
        shake *= 0.9f;
    }

    public float GetFarthestRoom(){
        float q = 0;
        for(int i = 0; i < Generator.me.Rooms.Count; i++){
            if(Vector3.Distance(Generator.me.Rooms[i].transform.position, /*Generator.me.Rooms[0].transform.position*/transform.position) > q){
                q = Vector3.Distance(Generator.me.Rooms[i].transform.position, transform.position);
            }
        }
        return q;
    }
    public Vector3 GetAverageRoomPosition(){
        Vector3 q = Vector3.zero;
        if(Generator.me.Rooms.Count > 0){
        for(int i = 0; i < Generator.me.Rooms.Count; i++){
           // if(Vector3.Distance(Generator.me.Rooms[i].transform.position, Generator.me.Rooms[0].transform.position) > q){
                q += Generator.me.Rooms[i].transform.position;
           // }
        }
        q /= Generator.me.Rooms.Count;
        }
        return q;
    }
}
