using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MoveCamera : MonoBehaviour
{
    public Transform cameraPosistion;
    void Update()
    {
        transform.position = cameraPosistion.position;
    }
}
