using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public class ObjectivePointer
    {
        public ObjectivePointer(Image PointerUI, Transform PointerTarget)
        {
            this.PointerUI = PointerUI;
            this.PointerTarget = PointerTarget;
        }
        public Image PointerUI;
        public Transform PointerTarget;
    }
    public GameObject ObjectivePointerPrefab;
    public Transform Canvas;
    public GameObject ObjectiveUI, MissionCompletedUI, GameCompletedUI, GoldUI;
    public TextMeshProUGUI ObjectiveText, GoldText;
    List<ObjectivePointer> ObjectivePointers;
    Camera PlayerCamera;
    float MinXY, MaxX, MaxY;
    int Gold = 0;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        PlayerCamera = Camera.main;
        ObjectivePointers = new List<ObjectivePointer>();
    }
    void Update()
    {
        HandleObjectivePointers();
    }
    public void HandleObjectiveUI()
    {
        ObjectiveText.text = MissionManager.Instance.CurrentObjective.Description;
        ObjectiveUI.SetActive(true);
        StartCoroutine(Deactivate(ObjectiveUI));
    }
    public void HandleMissionCompletedUI()
    {
        MissionCompletedUI.SetActive(true);
        StartCoroutine(Deactivate(MissionCompletedUI));
    }
    public void HandleGameCompletedUI()
    {
        GameCompletedUI.SetActive(true);
        StartCoroutine(Deactivate(GameCompletedUI));
    }
    public void HandleGoldUI()
    {
        if (!GoldUI.activeSelf) { GoldUI.SetActive(true); return; }
        if (Gold < MissionManager.Instance.CurrentObjective.Target)
        {
            GoldText.text = ++Gold+"";
            return;
        }
        GoldUI.SetActive(false);
    }
    IEnumerator Deactivate(GameObject Deactivatable)
    {
        yield return new WaitForSeconds(3);
        Deactivatable.SetActive(false);
    }
    public void Add(Transform PointerTarget, Color color = default)
    {
        GameObject NewPointer = Instantiate(ObjectivePointerPrefab, Canvas);
        Image PointerUI = NewPointer.GetComponent<Image>();
        PointerUI.color = color == default ? Color.green : color;
        ObjectivePointer NewOP = new ObjectivePointer(PointerUI, PointerTarget);
        ObjectivePointers.Add(NewOP);
    }
    public void Remove()
    {
        if (ObjectivePointers != null)
        {
            foreach (ObjectivePointer OP in ObjectivePointers)
            {
                Destroy(OP.PointerUI.gameObject);
            }
        }
        ObjectivePointers = new List<ObjectivePointer>();
    }
    void HandleObjectivePointers()
    {
        if (ObjectivePointers.Count == 0) { return; }
        foreach (ObjectivePointer OP in ObjectivePointers)
        {
            MinXY = OP.PointerUI.GetPixelAdjustedRect().width / 2;
            MaxX = Screen.width - MinXY;
            MaxY = Screen.height - MinXY;
            Vector2 Position = PlayerCamera.WorldToScreenPoint(OP.PointerTarget.position);
            if (Vector3.Dot((OP.PointerTarget.position - PlayerCamera.transform.position), PlayerCamera.transform.forward) < 0)
            {
                if (Position.x < Screen.width / 2)
                {
                    Position.x = MaxX;
                }
                else
                {
                    Position.x = MinXY;
                }
            }
            Position.x = Mathf.Clamp(Position.x, MinXY, MaxX);
            Position.y = Mathf.Clamp(Position.y, MinXY, MaxY);
            OP.PointerUI.transform.position = Position;
        }
    }
}
