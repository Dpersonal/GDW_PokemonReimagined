using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class QTEManager : MonoBehaviour
{
    //Prefab for the crosshair
    [SerializeField] private GameObject crossHair;
    private GameObject moveButtons;
    [SerializeField] private GameObject QTEDisplay;
    private GameObject canvas;
    [SerializeField] private float duration = 3f;
    //used for setting the exact spots for start and stop of QTE
    //not needed if using same screen ratios
    //if not using set positions in while loop
    private GameObject LB;
    private GameObject RB;

    public async Awaitable<float> PerformQTE() // add arguments as needed
    {
        //works using a lerp to get to move the crosshair
        //the closer the lerp is to 50% is the closer it is to the crosshair

        //value gives 1 if lerp is 0.5 and 0 if lerp is 0 or 1
        float elapsed = 0;
        float number = 0;
        //diable move buttons
        moveButtons = GameObject.FindGameObjectWithTag("MoveMenu");
        moveButtons.SetActive(false);

        QTEDisplay.SetActive(true);

        //get canvas for displaying crosshair
        canvas = GameObject.FindGameObjectWithTag("Canvas");

        LB = GameObject.FindGameObjectWithTag("LeftBoundry");
        RB = GameObject.FindGameObjectWithTag("RightBoundry");

        //spawn crosshair
        GameObject cross = Instantiate(crossHair, new Vector3(0, 0), Quaternion.identity);
        cross.transform.SetParent(canvas.transform, false);
        //a while loop that works each frame
        while (elapsed < duration)
        {
            //get position and move crosshair
            float p = elapsed / duration;
            cross.transform.position = Vector2.Lerp(LB.transform.position, RB.transform.position, p);


            if (Input.GetKeyDown(KeyCode.Space))
            {
                //when SPACE is pressed destroy the crosshair and return value between 0-1
                Destroy(cross);
                moveButtons.SetActive(true);
                QTEDisplay.SetActive(false);

                if (elapsed <= duration / 2)
                {
                    number = elapsed / (duration / 2);
                }
                else
                {
                    number = 1 - (elapsed - duration / 2) / duration;

                }
                return (number);
            }

            elapsed += Time.deltaTime;
            await Awaitable.NextFrameAsync();
        }
        //if nothing is pressed then return miss
        Destroy(cross);
        Debug.Log("Miss");
        moveButtons.SetActive(true);
        QTEDisplay.SetActive(false);
        return 0;
    }


    //used just for testing can be removed at any time
    public async void Testing()
    {
        float num = await PerformQTE();
        Debug.Log($" num: {num}");
    }
}