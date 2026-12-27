using UnityEngine;


    public class Warning : MonoBehaviour
    {
        [SerializeField] Transform cam;

        void Update()
        {
            transform.rotation=cam.transform.rotation;              //更新朝向使得朝向是摄像机的朝向
        }
   
    }
