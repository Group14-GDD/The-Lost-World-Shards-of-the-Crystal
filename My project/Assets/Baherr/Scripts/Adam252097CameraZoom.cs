using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Adam252097CameraZoom : MonoBehaviour
{
    private Camera Cam; 
	private float ScrollData; 
	public float ZoomSpeed; 
	public float TargetZoom; 
    private float UpperLimit; 
    private float LowerLimit; 
	
	
	void Start () {
		Cam = GetComponent<Camera>();
        UpperLimit = 6;
        LowerLimit = 4;
		TargetZoom = Cam.orthographicSize; 
	}
	
	
	void Update () {
		
		
		ScrollData = Input.GetAxis("Mouse ScrollWheel");
		TargetZoom = TargetZoom - ScrollData;
        
        
		TargetZoom = Mathf.Clamp(TargetZoom, LowerLimit, UpperLimit);

		Cam.orthographicSize = Mathf.Lerp(Cam.orthographicSize, TargetZoom, Time.deltaTime*ZoomSpeed);
	}
}
