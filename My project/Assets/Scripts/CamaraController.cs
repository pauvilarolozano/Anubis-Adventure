
using System;
using UnityEngine;


public class CamaraController : MonoBehaviour {

    private enum CameraStatus { INIT, TRANSITION, FOLLOWING}

    [SerializeField] private CynoController cynoController;

    private CameraStatus camerastatus; 

    private Transform cynoTransform;

    private float offset_back_distance;
    private float offset_up_distance;
    private Vector3 offset;

    private float offsetDash_back_distance;
    private float offsetDash_up_distance;
    private Vector3 offsetDash;

    private float cameraRotX;
    private float smooth;

    private float lateral_distance_curve;
    private float init_duration;
    private float transition_duration;
    private float t;

    private Vector3 p0; // init point
    private Vector3 p1; // control point (curve)
    private Vector3 p2; // final point    



    // Start is called before the first frame update
    void Start() {

        camerastatus = CameraStatus.INIT;
        cynoTransform = cynoController.getTransform();

        offset_back_distance = 12.0f;
        offset_up_distance = 12.5f;
        offset = new Vector3(0, offset_up_distance, 0);

        offsetDash_back_distance = 10.0f;
        offsetDash_up_distance = 0.8f;
        offsetDash = new Vector3(0, offsetDash_up_distance, 0);

        cameraRotX = 35;
        transform.rotation = Quaternion.Euler(cameraRotX, 0, 0);

        smooth = 0.3f;

        lateral_distance_curve = 40;
        init_duration = 1f;
        transition_duration = 1f;
        t = 0f;

        configureInitMovement();
    }

    // Update is called once per frame
    void Update() {

        cynoTransform = cynoController.getTransform();

        if (cynoTransform != null) {

            switch (camerastatus) {
                case CameraStatus.INIT:
                    t += Time.deltaTime;
                    transform.position = p0;
                    transform.LookAt(cynoTransform);

                    if (t >= init_duration) {
                        t = 0f;
                        camerastatus = CameraStatus.TRANSITION;
                    }

                    break;
                case CameraStatus.TRANSITION:
                    t += Time.deltaTime;

                    if (t >= transition_duration) {
                        t = 0f;
                        camerastatus = CameraStatus.FOLLOWING;
                    }
                    
                    Vector3 newPos = CalculateBezierPoint(t, p0, p1, p2);
                    transform.position = newPos;
                    transform.LookAt(cynoTransform);
                    break;

                default:
                    faseFollow(cynoTransform);
                    smooth = 0.9f;
                    break;
            }
        }
    }

    private void faseFollow(Transform cynoTransform) {

        float rot = (int)cynoTransform.eulerAngles.y;

        if (rot == 90) {
            offset.z = 0;
            offset.x = -offset_back_distance;

            offsetDash.z = 0;
            offsetDash.x = -offsetDash_back_distance;

        } else if (rot == 180) {
            offset.z = +offset_back_distance;
            offset.x = 0;

            offsetDash.z = +offsetDash_back_distance;
            offsetDash.x = 0;

        } else if (rot == 270) {
            offset.z = 0;
            offset.x = offset_back_distance;

            offsetDash.z = 0;
            offsetDash.x = offsetDash_back_distance;

        } else {
            offset.z = -offset_back_distance;
            offset.x = 0;

            offsetDash.z = -offsetDash_back_distance;
            offsetDash.x = 0;
        }

        if (!cynoController.getIsDashingUnder()) {
            transform.position = Vector3.Lerp(transform.position, cynoTransform.position + offset, smooth);

            Vector3 newRot = new Vector3(cameraRotX, 0, 0);
            newRot.y = cynoTransform.eulerAngles.y;

            transform.eulerAngles = Vector3.Lerp(transform.eulerAngles, newRot, smooth);

        } else {
            transform.position = Vector3.Lerp(transform.position, cynoTransform.position + offsetDash, smooth);

            Vector3 newRot = Vector3.zero;
            newRot.y = cynoTransform.eulerAngles.y;

            transform.eulerAngles = Vector3.Lerp(transform.eulerAngles, newRot, smooth);
        }
    }

    private void configureInitMovement() {

        float time_distance = init_duration + transition_duration;

        p0 = cynoTransform.position + cynoTransform.forward*cynoController.getForwardSpped()*(time_distance+2);
        p0 += cynoTransform.up*offset_up_distance;

        p1 = cynoTransform.position + cynoTransform.forward*cynoController.getForwardSpped()*(time_distance+1) - cynoTransform.right*lateral_distance_curve;
        p1 += cynoTransform.up*offset_up_distance;


        p2 = cynoTransform.position + cynoTransform.forward*cynoController.getForwardSpped()*time_distance;
        p2 = p2 - cynoTransform.forward*offset_back_distance + cynoTransform.up*offset_up_distance;
    }
    
    Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2) {
        float u = 1 - t;
        return u * u * p0 + 2 * u * t * p1 + t * t * p2;
    }
}
