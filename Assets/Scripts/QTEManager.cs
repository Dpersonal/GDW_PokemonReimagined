using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class QTEManager : MonoBehaviour
{
    //Prefab for the crosshair
    [SerializeField] private GameObject crossHair;
    [SerializeField] private GameObject QTEDisplay;
    [SerializeField] private float duration = 3f;
    //used for setting the exact spots for start and stop of QTE
    [SerializeField] private GameObject LB;
    [SerializeField] private GameObject RB;

    public async Awaitable<float> PerformQTE(int delayStart = 1000) 
    {
        //works using a lerp to get to move the crosshair
        //the closer the lerp is to 50% is the closer it is to the crosshair

        //value gives 1 if lerp is 0.5 and 0 if lerp is 0 or 1
        float elapsed = 0;
        float number = 0;

        QTEDisplay.SetActive(true);

        if (delayStart > 0) await Task.Delay(delayStart);

        //spawn crosshair
        GameObject cross = Instantiate(crossHair, new Vector3(0, 0), Quaternion.identity);
        cross.GetComponent<SpriteRenderer>().sortingOrder = 5;
        //a while loop that works each frame
        while (elapsed < duration)
        {
            //get position and move crosshair
            float p = elapsed / duration;
            cross.transform.position = Vector2.Lerp(LB.transform.position, RB.transform.position, p);


            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                //when SPACE is pressed destroy the crosshair and return value between 0-1
                Destroy(cross);
                QTEDisplay.SetActive(false);

                number = p * 2;
                if (number > 1) number = 2 - number;
                return (number);
            }

            elapsed += Time.deltaTime;
            await Awaitable.NextFrameAsync();
        }
        //if nothing is pressed then return miss
        Destroy(cross);
        Debug.Log("Miss");
        QTEDisplay.SetActive(false);
        return 0;
    }

    
}