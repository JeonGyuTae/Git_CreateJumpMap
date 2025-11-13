using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    public float checkRate = 0.05f;     // Ray를 쐈을 때 갱신할 시간
    private float lastCheckTime;        // 마지막으로 갱신한 시간
    public float maxCheckDistance;      // Ray 체크 사거리
    public LayerMask interactableLayerMask;         // 어떤 Layer가 달린 아이템을 추출?

    public GameObject curInteractGameObject;    // 상호작용 된 Object
    public IInteractable curInteractable;       // 상호작용 된 Object의 정보

    public TextMeshProUGUI promptText;          // Prompt에 출력할 정보
    private new Camera camera;

    void Start()
    {
        camera = Camera.main;
    }

    void Update()
    {
        if (Time.time - lastCheckTime > checkRate)
        {
            lastCheckTime = Time.time;

            Ray ray = camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));    // Ray의 시작점 (MainCamera가 주시하는 방향이 있기에 추가로 방향을 설정할 필요 X)
            RaycastHit hit;     // Ray와 충돌한 Object 정보

            if (Physics.Raycast(ray, out hit, maxCheckDistance, interactableLayerMask))     // 충돌했을 경우
            {
                if (hit.collider.gameObject != curInteractGameObject)           // 기존에 체크한 Object가 아닐 경우
                {
                    curInteractGameObject = hit.collider.gameObject;
                    curInteractable = hit.collider.GetComponent<IInteractable>();
                    SetPromptText();
                }
            }
            else    // 충돌하지 않았을 경우
            {
                curInteractGameObject = null;
                curInteractable = null;
                promptText.gameObject.SetActive(false);
            }
        }
    }

    private void SetPromptText()
    {
        promptText.gameObject.SetActive(true);
        promptText.text = curInteractable.GetInteractPrompt();
    }

    public void OnInteractInput(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && curInteractable != null)
        {
            curInteractable.OnInteract();
            curInteractGameObject = null;
            curInteractable = null;
            promptText.gameObject.SetActive(false);
        }
    }
}
