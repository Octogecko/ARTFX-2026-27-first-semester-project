using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SC_Palace_CameraLocker : MonoBehaviour
{

    public float Up, MinUp, Down, MinDown, Right, MinRight, Left, MinLeft;
    private Vector3 BasePos;

    private void Start()
    {
        BasePos = transform.position;
    }

    public void SetCamera()
    {
        Vector3 PlayerPos = FindAnyObjectByType<PlayerMovement>().transform.position;

        if (PlayerPos.y >= BasePos.y + Up && PlayerPos.y > BasePos.y + MinUp)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + Up - MinUp, transform.position.z);
        }
        else if (PlayerPos.y <= BasePos.y + Down && PlayerPos.y < BasePos.y - MinDown)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + Down - MinDown, transform.position.z);
        }

        if (PlayerPos.x >= BasePos.x + Right && PlayerPos.y > BasePos.x + MinRight)
        {
            transform.position = new Vector3(transform.position.x + Right - MinRight, transform.position.y, transform.position.z);
        }
        else if (PlayerPos.x <= BasePos.x + Left && PlayerPos.y < BasePos.x - MinLeft)
        {
            transform.position = new Vector3(transform.position.x + Left - MinLeft, transform.position.y, transform.position.z);
        }

    }
    public IEnumerator MoveCamera()
    {
        if (Up != 0 || Down != 0 || Right != 0 || Left != 0)
        {
            while (SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget == transform)
            {
                Vector3 PlayerPos = FindAnyObjectByType<PlayerMovement>().transform.position;
                if (Up != 0 && PlayerPos.y <= BasePos.y + Up && PlayerPos.y > BasePos.y + MinUp)
                {
                    transform.position = new Vector3(transform.position.x, PlayerPos.y - MinUp, transform.position.z);
                }
                else if (Down != 0 && PlayerPos.y >= BasePos.y - Down && PlayerPos.y < BasePos.y - MinDown)
                {
                    transform.position = new Vector3(transform.position.x, PlayerPos.y + MinDown, transform.position.z);
                }
                else if (PlayerPos.y < BasePos.y + Up && PlayerPos.y > BasePos.y + Down)
                {
                    transform.position = new Vector3(transform.position.x, BasePos.y, transform.position.z);
                }

                if (Left != 0 && PlayerPos.x >= BasePos.x + Left && PlayerPos.x < BasePos.x - MinLeft)
                {
                    transform.position = new Vector3(PlayerPos.x + MinLeft, transform.position.y, transform.position.z);
                }
                else if (Right != 0 && PlayerPos.x <= BasePos.x + Right && PlayerPos.x > BasePos.x + MinRight)
                {
                    transform.position = new Vector3(PlayerPos.x - MinRight, transform.position.y, transform.position.z);
                }
                
                yield return new WaitForEndOfFrame();
            }
            transform.position = BasePos;
        }
    }
}
