using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyableObject : MonoBehaviour
{
    public string objID;

    public void SetID(string objID)
    {
        this.objID = objID;
    }

    public void ReportDestruction()
    {
        FindAnyObjectByType<LevelMaster>().MarkObjectDestroyed(objID);
    }
}
