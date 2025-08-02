
using UnityEngine;
using static BoardUnit;

public class ArtEffects : MonoBehaviour
{
    public bool useCaptureEffect;
    public bool useSoundEffect;
    public float minForce = 5.0f; // 向上力的最小值
    public float maxForce = 10.0f; // 向上力的最大值
    public float minLateralForce = 1.0f; // 侧面力的最小值
    public float maxLateralForce = 3.0f; // 侧面力的最大值
    public float captureEffectDuration = 1.0f;
    // Start is called before the first frame update
    void Start()
    {
        useCaptureEffect = true;
        useSoundEffect = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject blackPiece;
    public GameObject whitePiece;
    public GameObject blackNormal;
    public GameObject whiteNormal;
    public GameObject blackUAV1;
    public GameObject whiteUAV1;
    public GameObject blackUAV2;
    public GameObject whiteUAV2;
    public void ChangePieceStyle(int style)
    {
        switch (style)
        {
            case 0:
                //boardcellPrefab = Resources.Load<GameObject>("Board_Cell_Cube");
                blackPiece = blackNormal;
                whitePiece = whiteNormal;
                break;
            case 1:
                blackPiece= blackUAV1;
                whitePiece= whiteUAV1;
                break;
            case 2:
                blackPiece = blackUAV2;
                whitePiece = whiteUAV2;
                break;
            default:

                Debug.Log("default");
                break;
        }
    }
    public void CaptureEffect(BoardUnit unit,BoardUnit.PieceType type)//type为最后提子时下的棋子的type，即与deadPiece类型相反。
    {
        if (useCaptureEffect)
        {
            float randomForce = Random.Range(minForce, maxForce);
            float randomLateralForce = Random.Range(minLateralForce, maxLateralForce);
            Vector3 lateralDirection = Random.value > 0.5f ? Vector3.right : Vector3.left;

            SoundEffect("capture");

            if (type == BoardUnit.PieceType.Black)
            {
                GameObject bp = Instantiate(whitePiece, unit.Position, unit.transform.rotation);
                bp.GetComponent<Rigidbody>().AddForce(Vector3.up * randomForce, ForceMode.Impulse);
                bp.GetComponent<Rigidbody>().AddForce(lateralDirection * randomLateralForce, ForceMode.Impulse);
                Destroy(bp, captureEffectDuration);
                
            }
            else {
                GameObject wp = Instantiate(blackPiece, unit.Position, unit.transform.rotation);
                wp.GetComponent<Rigidbody>().AddForce(Vector3.up * randomForce, ForceMode.Impulse);
                wp.GetComponent<Rigidbody>().AddForce(lateralDirection * randomLateralForce, ForceMode.Impulse);
                Destroy(wp, captureEffectDuration);
            }
            
        }
    }

    public AudioSource placeAudio;
    public AudioSource captureAudio;
    public void SoundEffect(string type)
    {
        if (useSoundEffect)
        {
            switch (type)
            {
                case "place":
                    placeAudio.Play();
                    break;
                case "capture":
                    captureAudio.Play();
                    break;
            }
        }
    }
}
